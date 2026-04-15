using Logistika.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Logistika.Infrastructure;

/// <summary>
/// Фабрика для создания DbContext во время design-time (миграции).
/// Позволяет dotnet-ef создавать миграции без запуска приложения.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // Загружаем строку подключения из конфига или используем дефолтную
        var config = AppConfiguration.Load();

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(config.ConnectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}
