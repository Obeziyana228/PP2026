using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Logistika.Controllers;
using Logistika.Infrastructure;
using Logistika.Models.Entities;

namespace Logistika.Views;

public partial class OrdersView : Window
{
    private readonly OrdersController _controller;

    public OrdersView() : this(ServiceLocator.GetService<OrdersController>()) { }

    public OrdersView(OrdersController controller)
    {
        InitializeComponent();
        _controller = controller;
        Loaded += async (_, _) => await LoadAsync();
    }

    private async System.Threading.Tasks.Task LoadAsync()
    {
        var status = (CmbStatus.SelectedItem as ComboBoxItem)?.Content?.ToString();
        var orders = await _controller.LoadOrdersAsync(status, TxtSearch.Text);
        GridOrders.ItemsSource = orders;
    }

    private async void TxtSearch_TextChanged(object? sender, TextChangedEventArgs e) => await LoadAsync();
    private async void CmbStatus_SelectionChanged(object? sender, SelectionChangedEventArgs e) => await LoadAsync();
    private async void BtnRefresh_Click(object? sender, RoutedEventArgs e) => await LoadAsync();

    private void BtnCreate_Click(object? sender, RoutedEventArgs e)
    {
        _controller.OpenCreateOrder(this);
        _ = LoadAsync();
    }

    private void BtnDetail_Click(object? sender, RoutedEventArgs e)
    {
        if (GridOrders.SelectedItem is Order order)
        {
            _controller.OpenOrderDetail(order, this);
            _ = LoadAsync();
        }
    }

    private void BtnDecision_Click(object? sender, RoutedEventArgs e)
    {
        if (GridOrders.SelectedItem is Order order)
            _controller.OpenDecisionPlanner(order, this);
    }

    private void GridOrders_DoubleTapped(object? sender, TappedEventArgs e)
    {
        if (GridOrders.SelectedItem is Order order)
        {
            _controller.OpenOrderDetail(order, this);
            _ = LoadAsync();
        }
    }
}
