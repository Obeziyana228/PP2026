using System;
using System.Linq;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Services;

/// <summary>Сервис для работы с заявками: создание, смена статуса, генерация номера</summary>
public class OrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>Сгенерировать уникальный номер заявки формата ORD-YYYYMMDD-XXXX</summary>
    public async Task<string> GenerateOrderNumberAsync()
    {
        var today = DateTime.UtcNow.ToString("yyyyMMdd");
        var prefix = $"ORD-{today}-";
        var lastOrder = await _db.Orders
            .Where(o => o.OrderNumber.StartsWith(prefix))
            .OrderByDescending(o => o.OrderNumber)
            .FirstOrDefaultAsync();

        int seq = 1;
        if (lastOrder != null)
        {
            // Формат: ORD-YYYYMMDD-XXXX => 3 части
            var lastDash = lastOrder.OrderNumber.LastIndexOf('-');
            if (lastDash >= 0 && int.TryParse(lastOrder.OrderNumber[(lastDash + 1)..], out int last))
                seq = last + 1;
        }

        return $"{prefix}{seq:D4}";
    }

    /// <summary>Изменить статус заявки с записью в историю</summary>
    public async Task ChangeStatusAsync(int orderId, string newStatus, string comment, int? userId)
    {
        var order = await _db.Orders.FindAsync(orderId)
            ?? throw new InvalidOperationException($"Заявка {orderId} не найдена");

        var history = new OrderStatusHistory
        {
            OrderId = orderId,
            OldStatus = order.Status,
            NewStatus = newStatus,
            Comment = comment,
            ChangedAt = DateTime.UtcNow,
            ChangedByUserId = userId
        };

        order.Status = newStatus;
        if (newStatus == "completed")
            order.ActualDeliveryDate = DateTime.UtcNow;

        _db.OrderStatusHistories.Add(history);
        await _db.SaveChangesAsync();

        Log.Information("Заявка {OrderId}: статус изменён {Old} -> {New}", orderId, history.OldStatus, newStatus);
    }
}
