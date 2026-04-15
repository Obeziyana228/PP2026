using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер списка транспортных средств</summary>
public class VehiclesController
{
    private readonly AppDbContext _db;

    public VehiclesController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Vehicle>> LoadVehiclesAsync(string? statusFilter = null)
    {
        try
        {
            var query = _db.Vehicles.AsQueryable();
            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "Все")
                query = query.Where(v => v.Status == statusFilter);

            return await query
                .Include(v => v.Driver)
                .OrderBy(v => v.LicensePlate)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка загрузки ТС");
            return new List<Vehicle>();
        }
    }

    public void OpenAddVehicle(Avalonia.Controls.Window owner)
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<VehicleEditController>();
        var view = new Views.VehicleEditView(ctrl, null);
        view.ShowDialog(owner);
    }

    public void OpenEditVehicle(Vehicle vehicle, Avalonia.Controls.Window owner)
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<VehicleEditController>();
        var view = new Views.VehicleEditView(ctrl, vehicle);
        view.ShowDialog(owner);
    }

    public async Task<bool> DeleteVehicleAsync(int vehicleId)
    {
        try
        {
            var vehicle = await _db.Vehicles.FindAsync(vehicleId);
            if (vehicle == null) return false;
            _db.Vehicles.Remove(vehicle);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка удаления ТС {Id}", vehicleId);
            return false;
        }
    }
}
