using System.Collections.Generic;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Dto;
using Logistika.Models.Entities;
using Logistika.Services;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер таблицы сравнения альтернатив</summary>
public class AlternativesController
{
    private readonly AppDbContext _db;
    private readonly ExportService _exportService;

    public List<DecisionAlternativeDto> Alternatives { get; private set; } = new();
    public Order? Order { get; private set; }

    public AlternativesController(AppDbContext db, ExportService exportService)
    {
        _db = db;
        _exportService = exportService;
    }

    public void SetData(List<DecisionAlternativeDto> alternatives, Order order)
    {
        Alternatives = alternatives;
        Order = order;
    }

    /// <summary>Применить выбранную альтернативу к заявке и сохранить решение</summary>
    public async Task<string?> ApplyAlternativeAsync(DecisionAlternativeDto selected, string weather, string traffic)
    {
        if (Order == null) return "Заявка не выбрана";

        try
        {
            var order = await _db.Orders.FindAsync(Order.Id);
            if (order == null) return "Заявка не найдена";

            order.VehicleId = selected.VehicleId;
            order.TotalCost = selected.TotalCost;
            order.Status = "planned";

            var decision = new DecisionRecord
            {
                OrderId = Order.Id,
                SelectedVehicleId = selected.VehicleId,
                CalculatedCost = selected.TotalCost,
                EstimatedTimeHours = selected.EstimatedTimeHours,
                ReliabilityScore = selected.ReliabilityScore,
                RiskCoefficient = selected.RiskCoefficient,
                WeatherCondition = weather,
                TrafficCondition = traffic,
                Justification = selected.Justification,
                CreatedByUserId = LoginController.CurrentUser?.Id
            };

            _db.DecisionRecords.Add(decision);
            await _db.SaveChangesAsync();

            Log.Information("Решение применено: заявка {OrderId}, ТС {VehicleId}", Order.Id, selected.VehicleId);
            return null;
        }
        catch (System.Exception ex)
        {
            Log.Error(ex, "Ошибка применения решения");
            return "Ошибка сохранения решения";
        }
    }

    public void ExportToCsv(string filePath)
    {
        _exportService.ExportAlternativesToCsv(Alternatives, filePath);
    }

    public void OpenReport(DecisionAlternativeDto selected, Avalonia.Controls.Window owner)
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<DecisionReportController>();
        ctrl.SetData(selected, Order!, Alternatives);
        var view = new Views.DecisionReportView(ctrl);
        view.ShowDialog(owner);
    }
}
