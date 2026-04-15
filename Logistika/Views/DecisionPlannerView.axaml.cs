using System.Threading;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Logistika.Controllers;
using Logistika.Infrastructure;
using Logistika.Models.Entities;

namespace Logistika.Views;

/// <summary>Экран планировщика решений DSS</summary>
public partial class DecisionPlannerView : Window
{
    private readonly DecisionPlannerController _controller;
    private CancellationTokenSource? _cts;

    public DecisionPlannerView() : this(ServiceLocator.GetService<DecisionPlannerController>()) { }

    public DecisionPlannerView(DecisionPlannerController controller, Order? preselectedOrder = null)
    {
        InitializeComponent();
        _controller = controller;

        Loaded += async (_, _) =>
        {
            var orders = await _controller.LoadPendingOrdersAsync();
            CmbOrder.ItemsSource = orders;

            if (preselectedOrder != null)
                foreach (var o in orders)
                    if (o.Id == preselectedOrder.Id) { CmbOrder.SelectedItem = o; break; }
        };
    }

    private void CmbOrder_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (CmbOrder.SelectedItem is Order order)
        {
            TxtInfoCargo.Text = $"{order.CargoWeightTon} т";
            TxtInfoDistance.Text = $"{order.DistanceKm} км";
            TxtInfoPriority.Text = order.Priority;
            PanelOrderInfo.IsVisible = true;
        }
        else
        {
            PanelOrderInfo.IsVisible = false;
        }

        PanelResult.IsVisible = false;
        BtnViewAlternatives.IsVisible = false;
        TxtError.IsVisible = false;
    }

    private async void BtnCalculate_Click(object? sender, RoutedEventArgs e)
    {
        if (CmbOrder.SelectedItem is not Order order)
        {
            TxtError.Text = "Выберите заявку";
            TxtError.IsVisible = true;
            return;
        }

        TxtError.IsVisible = false;
        PanelResult.IsVisible = false;
        BtnViewAlternatives.IsVisible = false;
        BtnCalculate.IsEnabled = false;
        BtnCancel.IsVisible = true;
        ProgressBar.IsVisible = true;

        _cts = new CancellationTokenSource();

        var weather = (CmbWeather.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "normal";
        var traffic = (CmbTraffic.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "medium";

        var error = await _controller.RunCalculationAsync(order, weather, traffic, _cts.Token);

        ProgressBar.IsVisible = false;
        BtnCancel.IsVisible = false;
        BtnCalculate.IsEnabled = true;

        if (error != null)
        {
            TxtError.Text = error;
            TxtError.IsVisible = true;
            return;
        }

        var count = _controller.LastAlternatives.Count;
        TxtResult.Text = $"Расчёт завершён. Найдено {count} вариантов. " +
                         $"Рекомендованный: {_controller.LastAlternatives.Find(a => a.IsRecommended)?.VehicleInfo}";
        PanelResult.IsVisible = true;
        BtnViewAlternatives.IsVisible = true;
    }

    private void BtnCancelCalc_Click(object? sender, RoutedEventArgs e)
    {
        _cts?.Cancel();
    }

    private void BtnViewAlternatives_Click(object? sender, RoutedEventArgs e)
    {
        _controller.OpenAlternatives(this);
    }
}
