using Avalonia.Controls;
using Avalonia.Interactivity;
using Logistika.Controllers;
using Logistika.Infrastructure;

namespace Logistika.Views;

public partial class AnalyticsView : Window
{
    private readonly AnalyticsController _controller;

    public AnalyticsView() : this(ServiceLocator.GetService<AnalyticsController>()) { }

    public AnalyticsView(AnalyticsController controller)
    {
        InitializeComponent();
        _controller = controller;
        Loaded += async (_, _) => await LoadAsync();
    }

    private async System.Threading.Tasks.Task LoadAsync()
    {
        ChartOrders.ItemsSource = await _controller.LoadOrdersByMonthAsync();
        ChartRevenue.ItemsSource = await _controller.LoadRevenueByMonthAsync();
        GridStatusStats.ItemsSource = await _controller.LoadOrderStatusStatsAsync();
        GridVehicleUtil.ItemsSource = await _controller.LoadVehicleUtilizationAsync();
    }

    private async void BtnRefresh_Click(object? sender, RoutedEventArgs e) => await LoadAsync();
}
