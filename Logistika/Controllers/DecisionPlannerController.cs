using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Dto;
using Logistika.Models.Entities;
using Logistika.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер планировщика решений DSS</summary>
public class DecisionPlannerController
{
    private readonly AppDbContext _db;
    private readonly DssService _dssService;

    // Результаты последнего расчёта — передаются в AlternativesView
    public List<DecisionAlternativeDto> LastAlternatives { get; private set; } = new();
    public Order? CurrentOrder { get; private set; }

    public DecisionPlannerController(AppDbContext db, DssService dssService)
    {
        _db = db;
        _dssService = dssService;
    }

    public async Task<List<Order>> LoadPendingOrdersAsync()
    {
        return await _db.Orders
            .Where(o => o.Status == "new" || o.Status == "planned")
            .Include(o => o.Client)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Запустить расчёт DSS для выбранной заявки.
    /// Возвращает null при успехе, иначе сообщение об ошибке.
    /// </summary>
    public async Task<string?> RunCalculationAsync(
        Order order,
        string weatherCondition,
        string trafficCondition,
        CancellationToken ct = default)
    {
        if (order.DistanceKm <= 0)
            return "Укажите расстояние в заявке перед расчётом";

        try
        {
            CurrentOrder = order;
            LastAlternatives = await _dssService.CalculateAlternativesAsync(
                order, weatherCondition, trafficCondition, ct);

            if (LastAlternatives.Count == 0)
                return "Нет доступных ТС для данной заявки. Проверьте грузоподъёмность и статус ТС.";

            return null;
        }
        catch (OperationCanceledException)
        {
            Log.Information("Расчёт DSS отменён пользователем");
            return "Расчёт отменён";
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка расчёта DSS");
            return "Ошибка расчёта. Проверьте данные и попробуйте снова.";
        }
    }

    /// <summary>Открыть таблицу альтернатив</summary>
    public void OpenAlternatives(Avalonia.Controls.Window owner)
    {
        if (LastAlternatives.Count == 0 || CurrentOrder == null) return;

        var ctrl = Infrastructure.ServiceLocator.GetService<AlternativesController>();
        ctrl.SetData(LastAlternatives, CurrentOrder);
        var view = new Views.AlternativesView(ctrl);
        view.ShowDialog(owner);
    }
}
