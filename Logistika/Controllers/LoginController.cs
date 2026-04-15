using System;
using System.Threading.Tasks;
using Logistika.Models;
using Logistika.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Logistika.Controllers;

/// <summary>Контроллер экрана входа и регистрации</summary>
public class LoginController
{
    private readonly AppDbContext _db;

    public static User? CurrentUser { get; private set; }

    public LoginController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<string?> LoginAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return "Введите логин и пароль";

        try
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Username == username
                                       && u.PasswordHash == password
                                       && u.IsActive);

            if (user == null)
                return "Неверный логин или пароль";

            CurrentUser = user;
            Log.Information("Вход выполнен: {Username} ({Role})", user.Username, user.Role);
            return null;
        }
        catch (Exception ex)
        {
            // Показываем полный текст ошибки для диагностики
            var msg = ex.InnerException?.Message ?? ex.Message;
            Log.Error(ex, "Ошибка при входе {Username}", username);
            return $"Ошибка БД: {msg}";
        }
    }

    public async Task<string?> RegisterAsync(string username, string password, string fullName)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return "Заполните все поля";

        if (password.Length < 4)
            return "Пароль должен содержать минимум 4 символа";

        try
        {
            var exists = await _db.Users.AnyAsync(u => u.Username == username);
            if (exists)
                return "Пользователь с таким логином уже существует";

            var user = new User
            {
                Username = username,
                PasswordHash = password,
                FullName = string.IsNullOrWhiteSpace(fullName) ? username : fullName,
                Role = "logist",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            Log.Information("Зарегистрирован: {Username}", username);
            return null;
        }
        catch (Exception ex)
        {
            // Показываем полный текст ошибки для диагностики
            var msg = ex.InnerException?.Message ?? ex.Message;
            Log.Error(ex, "Ошибка при регистрации {Username}", username);
            return $"Ошибка БД: {msg}";
        }
    }

    public static void Logout()
    {
        Log.Information("Выход: {Username}", CurrentUser?.Username);
        CurrentUser = null;
    }
}
