using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Logistika.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Controllers;

/// <summary>DTO для точки графика</summary>
public record ChartPoint(string Label, double Value);

/// <summary>Контроллер экрана аналитики</summary>
public class AnalyticsController
{
    private readonly AppDbContext _db;

    public AnalyticsController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>Загрузить данные о заявках по месяцам за последние N месяцев</summary>
    public async Task<List<ChartPoint>> LoadOrdersByMonthAsync(int months = 6)
    {
        try
        {
            var from = DateTime.UtcNow.AddMonths(-months);
            var orders = await _db.Orders
                .Where(o => o.CreatedAt >= from)
                .ToListAsync();

            return orders
                .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new ChartPoint(
                    $"{g.Key.Month:D2}/{g.Key.Year}",
                    g.Count()))
                .ToList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка загрузки аналитики заявок");
            return new List<ChartPoint>();
        }
    }

    /// <summary>Загрузить выручку по месяцам</summary>
    public async Task<List<ChartPoint>> LoadRevenueByMonthAsync(int months = 6)
    {
        try
        {
            var from = DateTime.UtcNow.AddMonths(-months);
            var orders = await _db.Orders
                .Where(o => o.CreatedAt >= from && o.Status == "completed" && o.TotalCost.HasValue)
                .ToListAsync();

            return orders
                .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new ChartPoint(
                    $"{g.Key.Month:D2}/{g.Key.Year}",
                    (double)g.Sum(o => o.TotalCost!.Value)))
                .ToList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка загрузки аналитики выручки");
            return new List<ChartPoint>();
        }
    }

    /// <summary>Загрузить загрузку ТС (% использования)</summary>
    public async Task<List<ChartPoint>> LoadVehicleUtilizationAsync()
    {
        try
        {
            var vehicles = await _db.Vehicles.ToListAsync();
            var activeOrders = await _db.Orders
                .Where(o => o.Status == "in_progress" || o.Status == "planned")
                .Select(o => o.VehicleId)
                .ToListAsync();

            return vehicles.Select(v => new ChartPoint(
                v.LicensePlate,
                activeOrders.Contains(v.Id) ? 100.0 : 0.0
            )).ToList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка загрузки загрузки ТС");
            return new List<ChartPoint>();
        }
    }

    /// <summary>Загрузить статистику по статусам заявок</summary>
    public async Task<List<ChartPoint>> LoadOrderStatusStatsAsync()
    {
        try
        {
            var stats = await _db.Orders
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            var statusNames = new Dictionary<string, string>
            {
                ["new"] = "Новые",
                ["planned"] = "Запланированные",
                ["in_progress"] = "В пути",
                ["completed"] = "Завершённые",
                ["cancelled"] = "Отменённые"
            };

            return stats.Select(s => new ChartPoint(
                statusNames.GetValueOrDefault(s.Status, s.Status),
                s.Count
            )).ToList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка загрузки статистики статусов");
            return new List<ChartPoint>();
        }
    }
}
