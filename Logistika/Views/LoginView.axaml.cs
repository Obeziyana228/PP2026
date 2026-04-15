using Avalonia.Controls;
using Avalonia.Interactivity;
using Logistika.Controllers;
using Logistika.Infrastructure;

namespace Logistika.Views;

/// <summary>Экран входа и регистрации пользователя</summary>
public partial class LoginView : Window
{
    private readonly LoginController _controller;

    // Публичный конструктор без параметров — требуется Avalonia XAML-загрузчику
    public LoginView() : this(ServiceLocator.GetService<LoginController>()) { }

    public LoginView(LoginController controller)
    {
        InitializeComponent();
        _controller = controller;
    }

    private async void BtnLogin_Click(object? sender, RoutedEventArgs e)
    {
        TxtLoginError.IsVisible = false;
        BtnLogin.IsEnabled = false;
        BtnLogin.Content = "Вход...";

        var error = await _controller.LoginAsync(
            TxtLoginUsername.Text ?? "",
            TxtLoginPassword.Text ?? "");

        BtnLogin.IsEnabled = true;
        BtnLogin.Content = "Войти";

        if (error != null)
        {
            TxtLoginError.Text = error;
            TxtLoginError.IsVisible = true;
            return;
        }

        // Успешный вход — открываем дашборд
        var dashCtrl = ServiceLocator.GetService<DashboardController>();
        var dashboard = new DashboardView(dashCtrl);
        dashboard.Show();
        Close();
    }

    private async void BtnRegister_Click(object? sender, RoutedEventArgs e)
    {
        TxtRegError.IsVisible = false;
        BtnRegister.IsEnabled = false;
        BtnRegister.Content = "Регистрация...";

        var error = await _controller.RegisterAsync(
            TxtRegUsername.Text ?? "",
            TxtRegPassword.Text ?? "",
            TxtRegFullName.Text ?? "");

        BtnRegister.IsEnabled = true;
        BtnRegister.Content = "Зарегистрироваться";

        if (error != null)
        {
            TxtRegError.Text = error;
            TxtRegError.IsVisible = true;
            return;
        }

        // Успешная регистрация — переключаем на вкладку входа
        TabControl.SelectedIndex = 0;
        TxtLoginUsername.Text = TxtRegUsername.Text;
        TxtRegError.IsVisible = false;
    }

    private void TabControl_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        // Сбрасываем ошибки при переключении вкладок
        if (TxtLoginError != null) TxtLoginError.IsVisible = false;
        if (TxtRegError != null) TxtRegError.IsVisible = false;
    }
}
