using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Logistika.Controllers;
using Logistika.Infrastructure;
using Logistika.Models.Entities;

namespace Logistika.Views;

/// <summary>Список клиентов</summary>
public partial class ClientsView : Window
{
    private readonly ClientsController _controller;
    private List<Client> _clients = new();

    public ClientsView() : this(ServiceLocator.GetService<ClientsController>()) { }

    public ClientsView(ClientsController controller)
    {
        InitializeComponent();
        _controller = controller;
        Loaded += async (_, _) => await LoadAsync();
    }

    private async System.Threading.Tasks.Task LoadAsync(string? search = null)
    {
        _clients = await _controller.LoadClientsAsync(search);
        GridClients.ItemsSource = _clients;
    }

    private async void TxtSearch_TextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadAsync(TxtSearch.Text);
    }

    private void BtnAdd_Click(object? sender, RoutedEventArgs e)
    {
        _controller.OpenAddClient(this);
        _ = LoadAsync(TxtSearch.Text);
    }

    private async void BtnRefresh_Click(object? sender, RoutedEventArgs e)
    {
        await LoadAsync(TxtSearch.Text);
    }

    private void GridClients_DoubleTapped(object? sender, TappedEventArgs e)
    {
        if (GridClients.SelectedItem is Client client)
        {
            _controller.OpenEditClient(client, this);
            _ = LoadAsync(TxtSearch.Text);
        }
    }
}
