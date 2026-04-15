using Avalonia.Controls;
using Avalonia.Interactivity;
using Logistika.Controllers;
using Logistika.Infrastructure;

namespace Logistika.Views;

public partial class OrderDetailView : Window
{
    private readonly OrderDetailController _controller;
    private readonly int _orderId;

    public OrderDetailView() : this(ServiceLocator.GetService<OrderDetailController>(), 0) { }

    public OrderDetailView(OrderDetailController controller, int orderId)
    {
        InitializeComponent();
        _controller = controller;
        _orderId = orderId;
        Loaded += async (_, _) => await LoadAsync();
    }

    private async System.Threading.Tasks.Task LoadAsync()
    {
        var order = await _controller.LoadOrderAsync(_orderId);
        if (order == null) { Close(); return; }

        TxtOrderNumber.Text = $"Заявка {order.OrderNumber}";
        TxtClient.Text = order.Client?.Name ?? "—";
        TxtStatus.Text = order.Status;
        TxtPriority.Text = order.Priority;
        TxtOrigin.Text = order.OriginWarehouse?.Name ?? "—";
        TxtDestination.Text = order.DestinationAddress;
        TxtDistance.Text = $"{order.DistanceKm} км";
        TxtCargo.Text = $"{order.CargoWeightTon} т — {order.CargoDescription}";
        TxtVehicle.Text = order.Vehicle != null
            ? $"{order.Vehicle.Model} ({order.Vehicle.LicensePlate})"
            : "Не назначено";
        TxtCost.Text = order.TotalCost.HasValue ? $"{order.TotalCost:N0} руб." : "—";
        TxtNotes.Text = order.Notes;

        GridHistory.ItemsSource = order.StatusHistory;
        GridDecisions.ItemsSource = order.Decisions;
    }

    private async void BtnChangeStatus_Click(object? sender, RoutedEventArgs e)
    {
        TxtStatusError.IsVisible = false;
        var newStatus = (CmbNewStatus.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
        var error = await _controller.ChangeStatusAsync(_orderId, newStatus, TxtStatusComment.Text ?? "");

        if (error != null)
        {
            TxtStatusError.Text = error;
            TxtStatusError.IsVisible = true;
            return;
        }

        await LoadAsync();
    }

    private async void BtnDecision_Click(object? sender, RoutedEventArgs e)
    {
        var order = await _controller.LoadOrderAsync(_orderId);
        if (order != null)
            _controller.OpenDecisionPlanner(order, this);
    }
}
