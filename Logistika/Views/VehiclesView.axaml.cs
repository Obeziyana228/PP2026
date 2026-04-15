using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Logistika.Controllers;
using Logistika.Infrastructure;
using Logistika.Models.Entities;

namespace Logistika.Views;

public partial class VehiclesView : Window
{
    private readonly VehiclesController _controller;

    public VehiclesView() : this(ServiceLocator.GetService<VehiclesController>()) { }

    public VehiclesView(VehiclesController controller)
    {
        InitializeComponent();
        _controller = controller;
        Loaded += async (_, _) => await LoadAsync();
    }

    private async System.Threading.Tasks.Task LoadAsync()
    {
        var filter = (CmbStatusFilter.SelectedItem as ComboBoxItem)?.Content?.ToString();
        var vehicles = await _controller.LoadVehiclesAsync(filter);
        GridVehicles.ItemsSource = vehicles;
    }

    private async void CmbStatusFilter_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        await LoadAsync();
    }

    private void BtnAdd_Click(object? sender, RoutedEventArgs e)
    {
        _controller.OpenAddVehicle(this);
        _ = LoadAsync();
    }

    private async void BtnRefresh_Click(object? sender, RoutedEventArgs e) => await LoadAsync();

    private void GridVehicles_DoubleTapped(object? sender, TappedEventArgs e)
    {
        if (GridVehicles.SelectedItem is Vehicle vehicle)
        {
            _controller.OpenEditVehicle(vehicle, this);
            _ = LoadAsync();
        }
    }
}
