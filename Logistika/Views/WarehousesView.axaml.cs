using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Logistika.Controllers;
using Logistika.Infrastructure;
using Logistika.Models.Entities;

namespace Logistika.Views;

public partial class WarehousesView : Window
{
    private readonly WarehousesController _controller;
    private Warehouse? _editingWarehouse;

    public WarehousesView() : this(ServiceLocator.GetService<WarehousesController>()) { }

    public WarehousesView(WarehousesController controller)
    {
        InitializeComponent();
        _controller = controller;
        Loaded += async (_, _) => await LoadAsync();
    }

    private async System.Threading.Tasks.Task LoadAsync()
    {
        GridWarehouses.ItemsSource = await _controller.LoadWarehousesAsync();
    }

    private void BtnAdd_Click(object? sender, RoutedEventArgs e)
    {
        _editingWarehouse = new Warehouse();
        TxtName.Text = "";
        TxtCity.Text = "";
        TxtAddress.Text = "";
        TxtError.IsVisible = false;
        PanelEdit.IsVisible = true;
    }

    private void GridWarehouses_DoubleTapped(object? sender, TappedEventArgs e)
    {
        if (GridWarehouses.SelectedItem is Warehouse w)
        {
            _editingWarehouse = w;
            TxtName.Text = w.Name;
            TxtCity.Text = w.City;
            TxtAddress.Text = w.Address;
            TxtError.IsVisible = false;
            PanelEdit.IsVisible = true;
        }
    }

    private async void BtnSave_Click(object? sender, RoutedEventArgs e)
    {
        if (_editingWarehouse == null) return;
        _editingWarehouse.Name = TxtName.Text ?? "";
        _editingWarehouse.City = TxtCity.Text ?? "";
        _editingWarehouse.Address = TxtAddress.Text ?? "";

        var error = await _controller.SaveWarehouseAsync(_editingWarehouse);
        if (error != null)
        {
            TxtError.Text = error;
            TxtError.IsVisible = true;
            return;
        }

        PanelEdit.IsVisible = false;
        await LoadAsync();
    }

    private void BtnCancelEdit_Click(object? sender, RoutedEventArgs e)
    {
        PanelEdit.IsVisible = false;
    }

    private async void BtnRefresh_Click(object? sender, RoutedEventArgs e) => await LoadAsync();
}
