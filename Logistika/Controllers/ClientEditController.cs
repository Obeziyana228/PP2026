using System;
using System.Threading.Tasks;
using FluentValidation;
using Logistika.Models;
using Logistika.Models.Entities;
using Logistika.Validators;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер формы добавления/редактирования клиента</summary>
public class ClientEditController
{
    private readonly AppDbContext _db;
    private readonly ClientValidator _validator;

    public ClientEditController(AppDbContext db, ClientValidator validator)
    {
        _db = db;
        _validator = validator;
    }

    /// <summary>Сохранить клиента (создать или обновить). Возвращает null при успехе.</summary>
    public async Task<string?> SaveAsync(Client client)
    {
        var result = await _validator.ValidateAsync(client);
        if (!result.IsValid)
            return string.Join("\n", result.Errors.ConvertAll(e => e.ErrorMessage));

        try
        {
            if (client.Id == 0)
            {
                client.CreatedAt = DateTime.UtcNow;
                _db.Clients.Add(client);
                Log.Information("Создан клиент: {Name}", client.Name);
            }
            else
            {
                _db.Clients.Update(client);
                Log.Information("Обновлён клиент: {Id} {Name}", client.Id, client.Name);
            }

            await _db.SaveChangesAsync();
            return null;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка сохранения клиента");
            return "Ошибка сохранения. Попробуйте снова.";
        }
    }
}
