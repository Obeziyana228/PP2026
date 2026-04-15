# Логистика DSS — Система принятия решений для логистической компании

## Стек
- .NET 8 + Avalonia UI 11.x
- PostgreSQL 15+
- EF Core 8 + Npgsql
- Serilog, FluentValidation, CsvHelper
- Архитектура: строгий MVC (без MVVM)

---

## Быстрый старт

### 1. Требования
- .NET 8 SDK
- PostgreSQL 15+ (запущен локально или удалённо)

### 2. Настройка подключения
Отредактируйте `Logistika/appsettings.json` (создаётся автоматически при первом запуске):
```json
{
  "ConnectionString": "Host=localhost;Port=5432;Database=logistika_db;Username=postgres;Password=ВАШ_ПАРОЛЬ"
}
```

### 3. Создание БД и миграции
```bash
# Создать БД в PostgreSQL
psql -U postgres -c "CREATE DATABASE logistika_db;"

# Применить миграции (из папки Logistika/)
cd Logistika
dotnet ef database update
```

Или применить SQL-схему вручную:
```bash
psql -U postgres -d logistika_db -f Logistika/Infrastructure/schema.sql
```

### 4. Запуск приложения
```bash
cd Logistika
dotnet run
```

### 5. Первый вход
- Логин: `admin`
- Пароль: `admin123`

Или зарегистрируйте нового пользователя через экран входа.

---

## Структура проекта

```
Logistika/
├── Models/
│   ├── Entities/          # EF Core сущности (User, Client, Vehicle, ...)
│   ├── Dto/               # DTO (DashboardKpiDto, DecisionAlternativeDto)
│   └── AppDbContext.cs    # DbContext с настройкой связей
├── Controllers/           # Один контроллер на каждый View
│   ├── LoginController.cs
│   ├── DashboardController.cs
│   ├── ClientsController.cs / ClientEditController.cs
│   ├── VehiclesController.cs / VehicleEditController.cs
│   ├── WarehousesController.cs
│   ├── OrdersController.cs / OrderCreateController.cs / OrderDetailController.cs
│   ├── DecisionPlannerController.cs
│   ├── AlternativesController.cs
│   ├── DecisionReportController.cs
│   ├── AnalyticsController.cs
│   └── SettingsController.cs
├── Views/                 # 15 окон (.axaml + .axaml.cs)
├── Services/
│   ├── DssService.cs      # Ядро DSS: расчёт альтернатив, оценка рисков
│   ├── OrderService.cs    # Генерация номеров, смена статусов
│   └── ExportService.cs   # Экспорт в CSV
├── Validators/            # FluentValidation
├── Infrastructure/
│   ├── AppConfiguration.cs        # Конфиг из appsettings.json
│   ├── DependencyInjection.cs     # Регистрация DI
│   ├── ServiceLocator.cs          # Статический доступ к DI
│   ├── DesignTimeDbContextFactory.cs
│   ├── LoggerFactory.cs           # Serilog
│   └── schema.sql                 # SQL-схема для ручного применения
└── Program.cs
```

---

## Паттерн навигации MVC

```csharp
// Открыть новое окно
var ctrl = ServiceLocator.GetService<OrderCreateController>();
var view = new OrderCreateView(ctrl);
view.Show();                    // немодальное
view.ShowDialog(parentWindow);  // модальное
```

---

## Как добавить новый экран (пример: 16-й экран DriversView)

1. Создать `Models/Entities/Driver.cs` (уже есть)
2. Создать `Controllers/DriversController.cs`:
```csharp
public class DriversController
{
    private readonly AppDbContext _db;
    public DriversController(AppDbContext db) { _db = db; }
    public async Task<List<Driver>> LoadAsync() =>
        await _db.Drivers.OrderBy(d => d.FullName).ToListAsync();
}
```
3. Создать `Views/DriversView.axaml` + `DriversView.axaml.cs`
4. Зарегистрировать в `Infrastructure/DependencyInjection.cs`:
```csharp
services.AddTransient<DriversController>();
```
5. Добавить кнопку навигации в `DashboardView.axaml` и обработчик в `DashboardController.cs`

---

## Формула расчёта DSS

```
BaseCost     = DistanceKm × TariffPerKm
FuelCost     = (FuelConsumption/100) × DistanceKm × FuelPrice
RiskCoeff    = WeatherCoeff × TrafficCoeff × UrgencyCoeff
RiskSurcharge = (BaseCost + FuelCost) × (RiskCoeff - 1)
TotalCost    = BaseCost + FuelCost + RiskSurcharge

EffectiveSpeed = BaseSpeed / (WeatherCoeff × TrafficCoeff)
TimeHours    = DistanceKm / EffectiveSpeed

Reliability  = 1 - (RiskCoeff - 1) - MaintenancePenalty
```

Взвешенная оценка альтернатив: Стоимость 40% + Надёжность 40% + Время 20%

---

## Итерации 2+

Следующие функции вынесены в итерацию 2:
- Интеграция карт (OpenStreetMap / Yandex Maps)
- Многопоточные расчёты DSS (параллельный перебор ТС)
- Кэширование запросов к БД (IMemoryCache)
- Роли пользователей с разграничением доступа (admin / logist / viewer)
- Уведомления о дедлайнах доставки
- Экспорт отчётов в PDF
- Автоматическое обновление статусов по расписанию
