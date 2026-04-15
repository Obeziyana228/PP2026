using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер списка складов</summary>
public class WarehousesController
{
    private readonly AppDbContext _db;

    public WarehousesController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Warehouse>> LoadWarehousesAsync()
    {
        try
        {
            return await _db.Warehouses.OrderBy(w => w.City).ThenBy(w => w.Name).ToListAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка загрузки складов");
            return new List<Warehouse>();
        }
    }

    public async Task<string?> SaveWarehouseAsync(Warehouse warehouse)
    {
        if (string.IsNullOrWhiteSpace(warehouse.Name))
            return "Название склада обязательно";
        if (string.IsNullOrWhiteSpace(warehouse.Address))
            return "Адрес склада обязателен";

        try
        {
            if (warehouse.Id == 0)
                _db.Warehouses.Add(warehouse);
            else
                _db.Warehouses.Update(warehouse);

            await _db.SaveChangesAsync();
            return null;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка сохранения склада");
            return "Ошибка сохранения";
        }
    }

    public async Task<bool> DeleteWarehouseAsync(int id)
    {
        try
        {
            var w = await _db.Warehouses.FindAsync(id);
            if (w == null) return false;
            w.IsActive = false;
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка удаления склада {Id}", id);
            return false;
        }
    }
}
