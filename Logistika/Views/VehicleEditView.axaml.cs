using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Logistika.Controllers;
using Logistika.Infrastructure;
using Logistika.Models.Entities;

namespace Logistika.Views;

public partial class VehicleEditView : Window
{
    private readonly VehicleEditController _controller;
    private readonly Vehicle _vehicle;

    public VehicleEditView() : this(ServiceLocator.GetService<VehicleEditController>(), null) { }

    public VehicleEditView(VehicleEditController controller, Vehicle? existing)
    {
        InitializeComponent();
        _controller = controller;
        _vehicle = existing ?? new Vehicle { LastMaintenanceDate = DateTime.UtcNow };

        Loaded += async (_, _) =>
        {
            var drivers = await _controller.LoadDriversAsync();
            CmbDriver.ItemsSource = drivers;

            if (existing != null)
            {
                TxtTitle.Text = "Редактирование ТС";
                TxtLicensePlate.Text = existing.LicensePlate;
                TxtModel.Text = existing.Model;
                TxtCapacity.Text = existing.LoadCapacityTon.ToString();
                TxtFuel.Text = existing.FuelConsumptionPer100Km.ToString();
                TxtTariff.Text = existing.TariffPerKm.ToString();

                // Выбираем тип
                foreach (var obj in CmbType.Items)
                    if (obj is ComboBoxItem item && item.Content?.ToString() == existing.Type)
                    { CmbType.SelectedItem = item; break; }

                // Выбираем водителя
                if (existing.DriverId.HasValue)
                    foreach (Driver d in drivers)
                        if (d.Id == existing.DriverId) { CmbDriver.SelectedItem = d; break; }
            }
        };
    }

    private async void BtnSave_Click(object? sender, RoutedEventArgs e)
    {
        TxtError.IsVisible = false;
        BtnSave.IsEnabled = false;

        _vehicle.LicensePlate = TxtLicensePlate.Text ?? "";
        _vehicle.Model = TxtModel.Text ?? "";
        _vehicle.Type = (CmbType.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "truck";

        if (!decimal.TryParse(TxtCapacity.Text, out var cap)) { ShowError("Некорректная грузоподъёмность"); return; }
        if (!decimal.TryParse(TxtFuel.Text, out var fuel)) { ShowError("Некорректный расход топлива"); return; }
        if (!decimal.TryParse(TxtTariff.Text, out var tariff)) { ShowError("Некорректный тариф"); return; }

        _vehicle.LoadCapacityTon = cap;
        _vehicle.FuelConsumptionPer100Km = fuel;
        _vehicle.TariffPerKm = tariff;
        _vehicle.DriverId = (CmbDriver.SelectedItem as Driver)?.Id;

        var error = await _controller.SaveAsync(_vehicle);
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
