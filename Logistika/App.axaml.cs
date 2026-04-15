using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Logistika.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Logistika;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Настраиваем логирование
        AppLogger.Configure();

        // Загружаем конфигурацию
        var config = AppConfiguration.Load();

        // Настраиваем DI-контейнер
        var services = new ServiceCollection();
        services.AddApplicationServices(config);
        var provider = services.BuildServiceProvider();

        // Инициализируем ServiceLocator
        ServiceLocator.Initialize(provider);

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new Views.LoginView();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
