using System;
using Logistika.Controllers;
using Logistika.Models;
using Logistika.Services;
using Logistika.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Logistika.Infrastructure;

/// <summary>Регистрация всех зависимостей приложения</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        AppConfiguration config)
    {
        // Глобальный фикс: Npgsql требует UTC для всех DateTime
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        // --- База данных ---
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(config.ConnectionString),
            ServiceLifetime.Transient);

        // --- Конфигурация ---
        services.AddSingleton(config);

        // --- Сервисы ---
        services.AddTransient<DssService>();
        services.AddTransient<ExportService>();
        services.AddTransient<OrderService>();

        // --- Валидаторы ---
        services.AddTransient<ClientValidator>();
        services.AddTransient<OrderValidator>();
        services.AddTransient<VehicleValidator>();

        // --- Контроллеры ---
        services.AddTransient<LoginController>();
        services.AddTransient<DashboardController>();
        services.AddTransient<ClientsController>();
        services.AddTransient<ClientEditController>();
        services.AddTransient<VehiclesController>();
        services.AddTransient<VehicleEditController>();
        services.AddTransient<WarehousesController>();
        services.AddTransient<OrdersController>();
        services.AddTransient<OrderCreateController>();
        services.AddTransient<OrderDetailController>();
        services.AddTransient<DecisionPlannerController>();
        services.AddTransient<AlternativesController>();
        services.AddTransient<DecisionReportController>();
        services.AddTransient<AnalyticsController>();
        services.AddTransient<SettingsController>();

        return services;
    }
}
