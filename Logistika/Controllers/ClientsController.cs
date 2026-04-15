using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер списка клиентов</summary>
public class ClientsController
{
    private readonly AppDbContext _db;

    public ClientsController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Client>> LoadClientsAsync(string? searchQuery = null)
    {
        try
        {
            var query = _db.Clients.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var q = searchQuery.ToLower();
                query = query.Where(c =>
                    c.Name.ToLower().Contains(q) ||
                    c.ContactPerson.ToLower().Contains(q) ||
                    c.Phone.Contains(q) ||
                    c.Inn.Contains(q));
            }

            return await query.OrderBy(c => c.Name).ToListAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка загрузки клиентов");
            return new List<Client>();
        }
    }

    public void OpenAddClient(Avalonia.Controls.Window owner)
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<ClientEditController>();
        var view = new Views.ClientEditView(ctrl, null);
        view.ShowDialog(owner);
    }

    public void OpenEditClient(Client client, Avalonia.Controls.Window owner)
    {
        var ctrl = Infrastructure.ServiceLocator.GetService<ClientEditController>();
        var view = new Views.ClientEditView(ctrl, client);
        view.ShowDialog(owner);
    }

    public async Task<bool> DeleteClientAsync(int clientId)
    {
        try
        {
            var client = await _db.Clients.FindAsync(clientId);
            if (client == null) return false;

            // Мягкое удаление
            client.IsActive = false;
            await _db.SaveChangesAsync();
            Log.Information("Клиент {Id} деактивирован", clientId);
            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка удаления клиента {Id}", clientId);
            return false;
        }
    }
}
