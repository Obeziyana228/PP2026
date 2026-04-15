using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Entities;
using Logistika.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер детального просмотра заявки</summary>
public class OrderDetailController
{
    private readonly AppDbContext _db;
    private readonly OrderService _orderService;

    public OrderDetailController(AppDbContext db, OrderService orderService)
    {
        _db = db;
        _orderService = orderService;
    }

    public async Task<Order?> LoadOrderAsync(int orderId)
    {
        try
        {
            return await _db.Orders
                .Include(o => o.Client)
                .Include(o => o.Vehicle).ThenInclude(v => v!.Driver)
                .Include(o => o.OriginWarehouse)
                .Include(o => o.DestinationWarehouse)
                .Include(o => o.StatusHistory).ThenInclude(h => h.ChangedByUser)
                .Include(o => o.Decisions).ThenInclude(d => d.SelectedVehicle)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка загрузки заявки {Id}", orderId);
            return null;
        }
    }

    public async Task<string?> ChangeStatusAsync(int orderId, string newStatus, string comment)
    {
        try
        {
            await _orderService.ChangeStatusAsync(orderId, newStatus, comment, LoginController.CurrentUser?.Id);
            return null;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка смены статуса заявки {Id}", orderId);
            return ex.Message;
        }
    }

    public void OpenDecisionPlanner(Order order, Avalonia.Controls.Window owner)
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<DecisionPlannerController>();
        var view = new Views.DecisionPlannerView(ctrl, order);
        view.ShowDialog(owner);
    }
}
