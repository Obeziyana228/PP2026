using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Entities;
using Logistika.Services;
using Logistika.Validators;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер создания новой заявки</summary>
public class OrderCreateController
{
    private readonly AppDbContext _db;
    private readonly OrderService _orderService;
    private readonly OrderValidator _validator;

    public OrderCreateController(AppDbContext db, OrderService orderService, OrderValidator validator)
    {
        _db = db;
        _orderService = orderService;
        _validator = validator;
    }

    public async Task<List<Client>> LoadClientsAsync()
    {
        return await _db.Clients.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<List<Warehouse>> LoadWarehousesAsync()
    {
        return await _db.Warehouses.Where(w => w.IsActive).OrderBy(w => w.Name).ToListAsync();
    }

    /// <summary>Создать заявку. Возвращает null при успехе, иначе сообщение об ошибке.</summary>
    public async Task<string?> CreateOrderAsync(Order order)
    {
        var result = await _validator.ValidateAsync(order);
        if (!result.IsValid)
            return string.Join("\n", result.Errors.ConvertAll(e => e.ErrorMessage));

        try
        {
            order.OrderNumber = await _orderService.GenerateOrderNumberAsync();
            order.CreatedAt = DateTime.UtcNow;
            order.Status = "new";
            order.CreatedByUserId = LoginController.CurrentUser?.Id;

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            Log.Information("Создана заявка {OrderNumber}", order.OrderNumber);
            return null;
        }
        catch (Exception ex)
        {
            var msg = ex.InnerException?.Message ?? ex.Message;
            Log.Error(ex, "Ошибка создания заявки");
            return $"Ошибка БД: {msg}";
        }
    }
}
