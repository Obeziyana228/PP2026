using Avalonia.Controls;
using Avalonia.Interactivity;
using Logistika.Controllers;
using Logistika.Infrastructure;
using Logistika.Models.Entities;

namespace Logistika.Views;

/// <summary>Форма добавления/редактирования клиента</summary>
public partial class ClientEditView : Window
{
    private readonly ClientEditController _controller;
    private readonly Client _client;

    public ClientEditView() : this(ServiceLocator.GetService<ClientEditController>(), null) { }

    public ClientEditView(ClientEditController controller, Client? existingClient)
    {
        InitializeComponent();
        _controller = controller;
        _client = existingClient ?? new Client();

        if (existingClient != null)
        {
            TxtTitle.Text = "Редактирование клиента";
            TxtName.Text = existingClient.Name;
            TxtContactPerson.Text = existingClient.ContactPerson;
            TxtPhone.Text = existingClient.Phone;
            TxtEmail.Text = existingClient.Email;
            TxtAddress.Text = existingClient.Address;
            TxtInn.Text = existingClient.Inn;
        }
    }

    private async void BtnSave_Click(object? sender, RoutedEventArgs e)
    {
        TxtError.IsVisible = false;
        BtnSave.IsEnabled = false;

        _client.Name = TxtName.Text ?? "";
        _client.ContactPerson = TxtContactPerson.Text ?? "";
        _client.Phone = TxtPhone.Text ?? "";
        _client.Email = TxtEmail.Text ?? "";
        _client.Address = TxtAddress.Text ?? "";
        _client.Inn = TxtInn.Text ?? "";

        var error = await _controller.SaveAsync(_client);
        BtnSave.IsEnabled = true;

        if (error != null)
        {
            TxtError.Text = error;
            TxtError.IsVisible = true;
            return;
        }

        Close();
    }

    private void BtnCancel_Click(object? sender, RoutedEventArgs e) => Close();
}
