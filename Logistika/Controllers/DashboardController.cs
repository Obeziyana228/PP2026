using System;
using System.Linq;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Dto;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер главной панели с KPI</summary>
public class DashboardController
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>Загрузить KPI для текущего месяца</summary>
    public async Task<DashboardKpiDto> LoadKpiAsync()
    {
        try
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            var ordersThisMonth = await _db.Orders
                .Where(o => o.CreatedAt >= monthStart)
                .ToListAsync();

            var kpi = new DashboardKpiDto
            {
                TotalOrdersThisMonth = ordersThisMonth.Count,
                ActiveOrders = await _db.Orders
                    .CountAsync(o => o.Status == "in_progress" || o.Status == "planned"),
                CompletedOrdersThisMonth = ordersThisMonth.Count(o => o.Status == "completed"),
                CancelledOrdersThisMonth = ordersThisMonth.Count(o => o.Status == "cancelled"),
                RevenueThisMonth = ordersThisMonth
                    .Where(o => o.Status == "completed" && o.TotalCost.HasValue)
                    .Sum(o => o.TotalCost!.Value),
                TotalVehicles = await _db.Vehicles.CountAsync(),
                AvailableVehicles = await _db.Vehicles.CountAsync(v => v.Status == "available"),
                TotalClients = await _db.Clients.CountAsync(c => c.IsActive),
                NewClientsThisMonth = await _db.Clients.CountAsync(c => c.CreatedAt >= monthStart)
            };

            // Среднее время доставки по завершённым заявкам месяца
            var completedWithDates = ordersThisMonth
                .Where(o => o.Status == "completed"
                         && o.ActualDeliveryDate.HasValue
                         && o.PlannedDeliveryDate.HasValue)
                .ToList();

            if (completedWithDates.Count > 0)
            {
                kpi.AverageDeliveryTimeHours = (decimal)completedWithDates
                    .Average(o => (o.ActualDeliveryDate!.Value - o.CreatedAt).TotalHours);
            }

            return kpi;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка загрузки KPI дашборда");
            return new DashboardKpiDto();
        }
    }

    /// <summary>Открыть экран заявок</summary>
    public void NavigateToOrders()
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<OrdersController>();
        var view = new Views.OrdersView(ctrl);
        view.Show();
    }

    /// <summary>Открыть экран клиентов</summary>
    public void NavigateToClients()
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<ClientsController>();
        var view = new Views.ClientsView(ctrl);
        view.Show();
    }

    /// <summary>Открыть экран автопарка</summary>
    public void NavigateToVehicles()
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<VehiclesController>();
        var view = new Views.VehiclesView(ctrl);
        view.Show();
    }

    /// <summary>Открыть планировщик решений</summary>
    public void NavigateToDecisionPlanner()
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<DecisionPlannerController>();
        var view = new Views.DecisionPlannerView(ctrl);
        view.Show();
    }

    /// <summary>Открыть аналитику</summary>
    public void NavigateToAnalytics()
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<AnalyticsController>();
        var view = new Views.AnalyticsView(ctrl);
        view.Show();
    }

    /// <summary>Открыть настройки</summary>
    public void NavigateToSettings()
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<SettingsController>();
        var view = new Views.SettingsView(ctrl);
        view.Show();
    }

    /// <summary>Открыть склады</summary>
    public void NavigateToWarehouses()
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<WarehousesController>();
        var view = new Views.WarehousesView(ctrl);
        view.Show();
    }
}
