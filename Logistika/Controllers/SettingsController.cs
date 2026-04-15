using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Logistika.Infrastructure;
using Logistika.Models;
using Logistika.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер экрана настроек</summary>
public class SettingsController
{
    private readonly AppDbContext _db;
    private readonly AppConfiguration _config;

    public SettingsController(AppDbContext db, AppConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public AppConfiguration GetCurrentConfig() => _config;

    public async Task<List<RiskSettings>> LoadRiskSettingsAsync()
    {
        try
        {
            return await _db.RiskSettings.OrderBy(r => r.Category).ThenBy(r => r.SettingKey).ToListAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка загрузки настроек рисков");
            return new List<RiskSettings>();
        }
    }

    public async Task<string?> SaveRiskSettingAsync(RiskSettings setting)
    {
        try
        {
            _db.RiskSettings.Update(setting);
            await _db.SaveChangesAsync();
            Log.Information("Настройка {Key} обновлена: {Value}", setting.SettingKey, setting.Value);
            return null;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка сохранения настройки {Key}", setting.SettingKey);
            return "Ошибка сохранения настройки";
        }
    }

    public string? SaveConnectionString(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            return "Строка подключения не может быть пустой";

        try
        {
            _config.ConnectionString = connectionString;
            _config.Save();
            Log.Information("Строка подключения обновлена");
            return null;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка сохранения строки подключения");
            return "Ошибка сохранения конфигурации";
        }
    }

    /// <summary>Проверить подключение к БД</summary>
    public async Task<string> TestConnectionAsync()
    {
        try
        {
            var canConnect = await _db.Database.CanConnectAsync();
            return canConnect ? "Подключение успешно" : "Не удалось подключиться к БД";
        }
        catch (Exception ex)
        {
            return $"Ошибка: {ex.Message}";
        }
    }
}
