using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Logistika.Controllers;
using Logistika.Infrastructure;
using Logistika.Models.Entities;

namespace Logistika.Views;

public partial class OrderCreateView : Window
{
    private readonly OrderCreateController _controller;

    public OrderCreateView() : this(ServiceLocator.GetService<OrderCreateController>()) { }

    public OrderCreateView(OrderCreateController controller)
    {
        InitializeComponent();
        _controller = controller;

        Loaded += async (_, _) =>
        {
            CmbClient.ItemsSource = await _controller.LoadClientsAsync();
            var warehouses = await _controller.LoadWarehousesAsync();
            CmbOriginWarehouse.ItemsSource = warehouses;
        };
    }

    private async void BtnSave_Click(object? sender, RoutedEventArgs e)
    {
        TxtError.IsVisible = false;
        BtnSave.IsEnabled = false;

        // Поддерживаем и точку и запятую как разделитель
        var culture = CultureInfo.InvariantCulture;
        var weightStr = TxtWeight.Text?.Replace(',', '.') ?? "";
        var distanceStr = TxtDistance.Text?.Replace(',', '.') ?? "";
        var volumeStr = TxtVolume.Text?.Replace(',', '.') ?? "";

        if (!decimal.TryParse(weightStr, NumberStyles.Any, culture, out var weight))
        { ShowError("Некорректный вес груза (пример: 5.5)"); return; }
        if (!decimal.TryParse(distanceStr, NumberStyles.Any, culture, out var distance))
        { ShowError("Некорректное расстояние (пример: 350)"); return; }

        decimal.TryParse(volumeStr, NumberStyles.Any, culture, out var volume);

        var order = new Order
        {
            ClientId = (CmbClient.SelectedItem as Client)?.Id ?? 0,
            DestinationAddress = TxtDestination.Text ?? "",
            OriginWarehouseId = (CmbOriginWarehouse.SelectedItem as Warehouse)?.Id,
            CargoWeightTon = weight,
            CargoVolumeM3 = volume,
            DistanceKm = distance,
            CargoDescription = TxtCargoDesc.Text ?? "",
            Priority = (CmbPriority.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "normal",
            PlannedDeliveryDate = DtpDelivery.SelectedDate.HasValue
                ? DateTime.SpecifyKind(DtpDelivery.SelectedDate.Value.DateTime, DateTimeKind.Utc)
                : null,
            Notes = TxtNotes.Text ?? ""
        };

        var error = await _controller.CreateOrderAsync(order);
        BtnSave.IsEnabled = true;

        if (error != null) { ShowError(error); return; }
        Close();
    }

    private void ShowError(string msg)
    {
        TxtError.Text = msg;
        TxtError.IsVisible = true;
        BtnSave.IsEnabled = true;
    }

    private void BtnCancel_Click(object? sender, RoutedEventArgs e) => Close();
}
