using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер журнала заявок</summary>
public class OrdersController
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Order>> LoadOrdersAsync(string? statusFilter = null, string? searchQuery = null)
    {
        try
        {
            var query = _db.Orders
                .Include(o => o.Client)
                .Include(o => o.Vehicle)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "Все")
                query = query.Where(o => o.Status == statusFilter);

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var q = searchQuery.ToLower();
                query = query.Where(o =>
                    o.OrderNumber.ToLower().Contains(q) ||
                    (o.Client != null && o.Client.Name.ToLower().Contains(q)) ||
                    o.DestinationAddress.ToLower().Contains(q));
            }

            return await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка загрузки заявок");
            return new List<Order>();
        }
    }

    public void OpenCreateOrder(Avalonia.Controls.Window owner)
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<OrderCreateController>();
        var view = new Views.OrderCreateView(ctrl);
        view.ShowDialog(owner);
    }

    public void OpenOrderDetail(Order order, Avalonia.Controls.Window owner)
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<OrderDetailController>();
        var view = new Views.OrderDetailView(ctrl, order.Id);
        view.ShowDialog(owner);
    }

    public void OpenDecisionPlanner(Order order, Avalonia.Controls.Window owner)
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<DecisionPlannerController>();
        var view = new Views.DecisionPlannerView(ctrl, order);
        view.ShowDialog(owner);
    }
}
