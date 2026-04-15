using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Dto;
using Logistika.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Services;

/// <summary>
/// Ядро системы поддержки принятия решений (DSS).
/// Рассчитывает альтернативы маршрутов и ТС, оценивает риски.
/// </summary>
public class DssService
{
    private readonly AppDbContext _db;

    public DssService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Рассчитать альтернативы для заявки.
    /// Возвращает список вариантов, отсортированных по итоговой оценке.
    /// </summary>
    public async Task<List<DecisionAlternativeDto>> CalculateAlternativesAsync(
        Order order,
        string weatherCondition,
        string trafficCondition,
        CancellationToken ct = default)
    {
        Log.Information("DSS: расчёт альтернатив для заявки {OrderNumber}", order.OrderNumber);

        // Загружаем коэффициенты рисков из БД
        var riskSettings = await _db.RiskSettings.ToListAsync(ct);
        var fuelPrice = GetSetting(riskSettings, "fuel_price_per_liter");
        var idleCost = GetSetting(riskSettings, "idle_cost_per_hour");
        var weatherCoeff = GetSetting(riskSettings, $"weather_{weatherCondition}");
        var trafficCoeff = GetSetting(riskSettings, $"traffic_{trafficCondition}");
        var urgencyCoeff = GetSetting(riskSettings, $"urgency_{MapPriority(order.Priority)}");

        // Фильтруем доступные ТС по грузоподъёмности и статусу
        var vehicles = await _db.Vehicles
            .Include(v => v.Driver)
            .Where(v => v.Status == "available"
                     && v.LoadCapacityTon >= order.CargoWeightTon)
            .ToListAsync(ct);

        if (vehicles.Count == 0)
        {
            Log.Warning("DSS: нет доступных ТС для заявки {OrderNumber}", order.OrderNumber);
            return new List<DecisionAlternativeDto>();
        }

        var alternatives = new List<DecisionAlternativeDto>();

        foreach (var vehicle in vehicles)
        {
            var alt = CalculateForVehicle(
                vehicle, order, fuelPrice, idleCost,
                weatherCoeff, trafficCoeff, urgencyCoeff,
                weatherCondition, trafficCondition);
            alternatives.Add(alt);
        }

        // Нормализуем оценку надёжности и определяем рекомендацию
        NormalizeAndRank(alternatives);

        Log.Information("DSS: рассчитано {Count} альтернатив", alternatives.Count);
        return alternatives;
    }

    private DecisionAlternativeDto CalculateForVehicle(
        Vehicle vehicle, Order order,
        decimal fuelPrice, decimal idleCost,
        decimal weatherCoeff, decimal trafficCoeff, decimal urgencyCoeff,
        string weatherCondition, string trafficCondition)
    {
        // Базовая стоимость: расстояние × тариф
        var baseCost = order.DistanceKm * vehicle.TariffPerKm;

        // Стоимость топлива: (расход/100) × расстояние × цена
        var fuelCost = (vehicle.FuelConsumptionPer100Km / 100m) * order.DistanceKm * fuelPrice;

        // Суммарный коэффициент риска
        var riskCoeff = weatherCoeff * trafficCoeff * urgencyCoeff;

        // Надбавка за риск
        var riskSurcharge = (baseCost + fuelCost) * (riskCoeff - 1m);

        var totalCost = baseCost + fuelCost + riskSurcharge;

        // Расчёт времени: скорость зависит от типа ТС и условий
        var baseSpeedKmh = GetBaseSpeed(vehicle.Type);
        var effectiveSpeed = baseSpeedKmh / (weatherCoeff * trafficCoeff);
        var timeHours = order.DistanceKm / effectiveSpeed;

        // Оценка надёжности (0..1): чем меньше риск и новее ТС — тем выше
        var maintenanceDays = (decimal)(DateTime.UtcNow - vehicle.LastMaintenanceDate).TotalDays;
        var maintenancePenalty = Math.Min(maintenanceDays / 365.0m, 0.3m);
        var reliability = Math.Max(0m, 1m - (riskCoeff - 1m) - maintenancePenalty);

        var riskLevel = riskCoeff switch
        {
            <= 1.1m => "Низкий",
            <= 1.3m => "Средний",
            _ => "Высокий"
        };

        return new DecisionAlternativeDto
        {
            VehicleId = vehicle.Id,
            VehicleInfo = $"{vehicle.Model} ({vehicle.LicensePlate}) — {vehicle.LoadCapacityTon}т",
            DriverName = vehicle.Driver?.FullName ?? "Водитель не назначен",
            TotalCost = Math.Round(totalCost, 2),
            EstimatedTimeHours = Math.Round(timeHours, 1),
            ReliabilityScore = Math.Round(reliability, 3),
            RiskCoefficient = Math.Round(riskCoeff, 3),
            RiskLevel = riskLevel,
            BaseCost = Math.Round(baseCost, 2),
            FuelCost = Math.Round(fuelCost, 2),
            RiskSurcharge = Math.Round(riskSurcharge, 2),
            Justification = BuildJustification(vehicle, totalCost, timeHours, reliability, riskLevel,
                weatherCondition, trafficCondition)
        };
    }

    private static void NormalizeAndRank(List<DecisionAlternativeDto> alternatives)
    {
        if (alternatives.Count == 0) return;

        var minCost = alternatives.Min(a => a.TotalCost);
        var maxReliability = alternatives.Max(a => a.ReliabilityScore);
        var minTime = alternatives.Min(a => a.EstimatedTimeHours);

        // Взвешенная оценка: стоимость 40%, надёжность 40%, время 20%
        foreach (var alt in alternatives)
        {
            var costScore = minCost > 0 ? minCost / alt.TotalCost : 1m;
            var reliabilityScore = maxReliability > 0 ? alt.ReliabilityScore / maxReliability : 1m;
            var timeScore = alt.EstimatedTimeHours > 0 ? minTime / alt.EstimatedTimeHours : 1m;

            alt.ReliabilityScore = Math.Round(
                costScore * 0.4m + reliabilityScore * 0.4m + timeScore * 0.2m, 3);
        }

        // Лучший вариант — рекомендованный
        var best = alternatives.OrderByDescending(a => a.ReliabilityScore).First();
        best.IsRecommended = true;
    }

    private static string BuildJustification(
        Vehicle vehicle, decimal cost, decimal time, decimal reliability,
        string riskLevel, string weather, string traffic)
    {
        return $"ТС {vehicle.Model} ({vehicle.LicensePlate}): " +
               $"грузоподъёмность {vehicle.LoadCapacityTon}т, " +
               $"расчётная стоимость {cost:N0} руб., " +
               $"время в пути ~{time:N1} ч., " +
               $"уровень риска: {riskLevel} " +
               $"(погода: {weather}, трафик: {traffic}).";
    }

    private static decimal GetBaseSpeed(string vehicleType) => vehicleType switch
    {
        "van" => 90m,
        "refrigerator" => 75m,
        "tanker" => 65m,
        _ => 80m // truck
    };

    private static string MapPriority(string priority) => priority switch
    {
        "urgent" => "urgent",
        "high" => "high",
        _ => "normal"
    };

    private static decimal GetSetting(List<RiskSettings> settings, string key)
    {
        var s = settings.FirstOrDefault(x => x.SettingKey == key);
        return s?.Value ?? 1.0m;
    }
}
