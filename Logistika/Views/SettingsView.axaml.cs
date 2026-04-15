using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Logistika.Controllers;
using Logistika.Infrastructure;
using Logistika.Models.Entities;

namespace Logistika.Views;

public partial class SettingsView : Window
{
    private readonly SettingsController _controller;

    public SettingsView() : this(ServiceLocator.GetService<SettingsController>()) { }

    public SettingsView(SettingsController controller)
    {
        InitializeComponent();
        _controller = controller;

        Loaded += async (_, _) =>
        {
            TxtConnectionString.Text = _controller.GetCurrentConfig().ConnectionString;
            GridRiskSettings.ItemsSource = await _controller.LoadRiskSettingsAsync();
        };
    }

    private async void BtnTestConnection_Click(object? sender, RoutedEventArgs e)
    {
        BtnTestConnection.IsEnabled = false;
        var result = await _controller.TestConnectionAsync();
        BtnTestConnection.IsEnabled = true;

        TxtConnectionResult.Text = result;
        TxtConnectionResult.Foreground = result.Contains("успешно")
            ? Brushes.Green : Brushes.Red;
        TxtConnectionResult.IsVisible = true;
    }

    private void BtnSaveConnection_Click(object? sender, RoutedEventArgs e)
    {
        var error = _controller.SaveConnectionString(TxtConnectionString.Text ?? "");
        TxtConnectionResult.Text = error ?? "Строка подключения сохранена";
        TxtConnectionResult.Foreground = error == null ? Brushes.Green : Brushes.Red;
        TxtConnectionResult.IsVisible = true;
    }

    private async void BtnSaveRisk_Click(object? sender, RoutedEventArgs e)
    {
        if (GridRiskSettings.SelectedItem is not RiskSettings setting) return;

        var error = await _controller.SaveRiskSettingAsync(setting);
        TxtRiskResult.Text = error ?? "✅ Сохранено";
        TxtRiskResult.Foreground = error == null ? Brushes.Green : Brushes.Red;
        TxtRiskResult.IsVisible = true;
    }
}
