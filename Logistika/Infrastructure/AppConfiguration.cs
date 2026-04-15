using System.IO;
using System.Text.Json;

namespace Logistika.Infrastructure;

/// <summary>Конфигурация приложения, хранится в appsettings.json</summary>
public class AppConfiguration
{
    private static readonly string ConfigPath = "appsettings.json";

    public string ConnectionString { get; set; } =
        "Host=localhost;Port=5432;Database=logistika_db;Username=postgres;Password=postgres";

    public string LogLevel { get; set; } = "Information";

    /// <summary>Загрузить конфигурацию из файла</summary>
    public static AppConfiguration Load()
    {
        if (!File.Exists(ConfigPath))
        {
            var defaultConfig = new AppConfiguration();
            defaultConfig.Save();
            return defaultConfig;
        }

        var json = File.ReadAllText(ConfigPath);
        return JsonSerializer.Deserialize<AppConfiguration>(json) ?? new AppConfiguration();
    }

    /// <summary>Сохранить конфигурацию в файл</summary>
    public void Save()
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ConfigPath, json);
    }
}
