using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Logistika.Controllers;
using Logistika.Infrastructure;

namespace Logistika.Views;

/// <summary>Главная панель с KPI и навигацией</summary>
public partial class DashboardView : Window
{
    private readonly DashboardController _controller;

    public DashboardView() : this(ServiceLocator.GetService<DashboardController>()) { }

    public DashboardView(DashboardController controller)
    {
        InitializeComponent();
        _controller = controller;
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object? sender, RoutedEventArgs e)
    {
        // Отображаем текущего пользователя
        TxtCurrentUser.Text = $"👤 {LoginController.CurrentUser?.FullName ?? LoginController.CurrentUser?.Username}";

        await RefreshKpiAsync();
    }

    private async System.Threading.Tasks.Task RefreshKpiAsync()
    {
        var kpi = await _controller.LoadKpiAsync();

        TxtTotalOrders.Text = kpi.TotalOrdersThisMonth.ToString();
        TxtActiveOrders.Text = kpi.ActiveOrders.ToString();
        TxtAvailableVehicles.Text = $"{kpi.AvailableVehicles} / {kpi.TotalVehicles}";
        TxtRevenue.Text = $"{kpi.RevenueThisMonth:N0} ₽";
        TxtCompleted.Text = kpi.CompletedOrdersThisMonth.ToString();
        TxtTotalClients.Text = kpi.TotalClients.ToString();
        TxtLastUpdate.Text = $"Обновлено: {DateTime.Now:HH:mm:ss}";
    }

    private void BtnNavDashboard_Click(object? sender, RoutedEventArgs e)
    {
        // Уже на дашборде — обновляем KPI
        _ = RefreshKpiAsync();
    }

    private void BtnNavOrders_Click(object? sender, RoutedEventArgs e)
    {
        _controller.NavigateToOrders();
    }

    private void BtnNavClients_Click(object? sender, RoutedEventArgs e)
    {
        _controller.NavigateToClients();
    }

    private void BtnNavVehicles_Click(object? sender, RoutedEventArgs e)
    {
        _controller.NavigateToVehicles();
    }

    private void BtnNavWarehouses_Click(object? sender, RoutedEventArgs e)
    {
        _controller.NavigateToWarehouses();
    }

    private void BtnNavDecision_Click(object? sender, RoutedEventArgs e)
    {
        _controller.NavigateToDecisionPlanner();
    }

    private void BtnNavAnalytics_Click(object? sender, RoutedEventArgs e)
    {
        _controller.NavigateToAnalytics();
    }

    private void BtnNavSettings_Click(object? sender, RoutedEventArgs e)
    {
        _controller.NavigateToSettings();
    }

    private void BtnQuickOrder_Click(object? sender, RoutedEventArgs e)
    {
        var ctrl = ServiceLocator.GetService<OrderCreateController>();
        var view = new OrderCreateView(ctrl);
        view.ShowDialog(this);
        _ = RefreshKpiAsync();
    }

    private void BtnQuickDecision_Click(object? sender, RoutedEventArgs e)
    {
        _controller.NavigateToDecisionPlanner();
    }

    private void BtnLogout_Click(object? sender, RoutedEventArgs e)
    {
        LoginController.Logout();
        var loginView = new LoginView();
        loginView.Show();
        Close();
    }
}
