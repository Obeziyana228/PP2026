using System;
using Microsoft.Extensions.DependencyInjection;

namespace Logistika.Infrastructure;

/// <summary>
/// Статический локатор сервисов — точка доступа к DI-контейнеру.
/// Используется для создания контроллеров из View-кода.
/// </summary>
public static class ServiceLocator
{
    private static IServiceProvider? _provider;

    public static void Initialize(IServiceProvider provider)
    {
        _provider = provider;
    }

    public static T GetService<T>() where T : notnull
    {
        if (_provider == null)
            throw new InvalidOperationException("ServiceLocator не инициализирован. Вызовите Initialize() при старте приложения.");
        return _provider.GetRequiredService<T>();
    }

    public static T? GetOptionalService<T>() where T : class
    {
        return _provider?.GetService<T>();
    }
}
