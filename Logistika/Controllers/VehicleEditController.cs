using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Entities;
using Logistika.Validators;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер формы редактирования ТС</summary>
public class VehicleEditController
{
    private readonly AppDbContext _db;
    private readonly VehicleValidator _validator;

    public VehicleEditController(AppDbContext db, VehicleValidator validator)
    {
        _db = db;
        _validator = validator;
    }

    public async Task<List<Driver>> LoadDriversAsync()
    {
        return await _db.Drivers.Where(d => d.IsActive).OrderBy(d => d.FullName).ToListAsync();
    }

    public async Task<string?> SaveAsync(Vehicle vehicle)
    {
        var result = await _validator.ValidateAsync(vehicle);
        if (!result.IsValid)
            return string.Join("\n", result.Errors.ConvertAll(e => e.ErrorMessage));

        try
        {
            if (vehicle.Id == 0)
            {
                _db.Vehicles.Add(vehicle);
                Log.Information("Добавлено ТС: {Plate}", vehicle.LicensePlate);
            }
            else
            {
                _db.Vehicles.Update(vehicle);
                Log.Information("Обновлено ТС: {Id} {Plate}", vehicle.Id, vehicle.LicensePlate);
            }

            await _db.SaveChangesAsync();
            return null;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка сохранения ТС");
            return "Ошибка сохранения. Попробуйте снова.";
        }
    }
}
