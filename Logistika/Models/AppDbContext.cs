using Logistika.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Logistika.Models;

/// <summary>Основной контекст базы данных приложения</summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<DecisionRecord> DecisionRecords => Set<DecisionRecord>();
    public DbSet<RiskSettings> RiskSettings => Set<RiskSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── users ──────────────────────────────────────────────
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Username).HasColumnName("username");
            e.Property(x => x.PasswordHash).HasColumnName("password_hash");
            e.Property(x => x.FullName).HasColumnName("full_name");
            e.Property(x => x.Role).HasColumnName("role");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasIndex(x => x.Username).IsUnique();
        });

        // ── clients ────────────────────────────────────────────
        modelBuilder.Entity<Client>(e =>
        {
            e.ToTable("clients");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
            e.Property(x => x.ContactPerson).HasColumnName("contact_person");
            e.Property(x => x.Phone).HasColumnName("phone");
            e.Property(x => x.Email).HasColumnName("email");
            e.Property(x => x.Address).HasColumnName("address");
            e.Property(x => x.Inn).HasColumnName("inn");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.IsActive).HasColumnName("is_active");
        });

        // ── drivers ────────────────────────────────────────────
        modelBuilder.Entity<Driver>(e =>
        {
            e.ToTable("drivers");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.FullName).HasColumnName("full_name");
            e.Property(x => x.LicenseNumber).HasColumnName("license_number");
            e.Property(x => x.Phone).HasColumnName("phone");
            e.Property(x => x.Status).HasColumnName("status");
            e.Property(x => x.HiredAt).HasColumnName("hired_at");
            e.Property(x => x.IsActive).HasColumnName("is_active");
        });

        // ── vehicles ───────────────────────────────────────────
        modelBuilder.Entity<Vehicle>(e =>
        {
            e.ToTable("vehicles");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.LicensePlate).HasColumnName("license_plate");
            e.Property(x => x.Model).HasColumnName("model");
            e.Property(x => x.Type).HasColumnName("type");
            e.Property(x => x.LoadCapacityTon).HasColumnName("load_capacity_ton");
            e.Property(x => x.FuelConsumptionPer100Km).HasColumnName("fuel_consumption_per100_km");
            e.Property(x => x.TariffPerKm).HasColumnName("tariff_per_km");
            e.Property(x => x.Status).HasColumnName("status");
            e.Property(x => x.LastMaintenanceDate).HasColumnName("last_maintenance_date");
            e.Property(x => x.DriverId).HasColumnName("driver_id");
        });

        // ── warehouses ─────────────────────────────────────────
        modelBuilder.Entity<Warehouse>(e =>
        {
            e.ToTable("warehouses");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
            e.Property(x => x.Address).HasColumnName("address");
            e.Property(x => x.City).HasColumnName("city");
            e.Property(x => x.CapacityM3).HasColumnName("capacity_m3");
            e.Property(x => x.OccupiedM3).HasColumnName("occupied_m3");
            e.Property(x => x.ContactPhone).HasColumnName("contact_phone");
            e.Property(x => x.IsActive).HasColumnName("is_active");
        });

        // ── orders ─────────────────────────────────────────────
        modelBuilder.Entity<Order>(e =>
        {
            e.ToTable("orders");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.OrderNumber).HasColumnName("order_number");
            e.Property(x => x.ClientId).HasColumnName("client_id");
            e.Property(x => x.VehicleId).HasColumnName("vehicle_id");
            e.Property(x => x.OriginWarehouseId).HasColumnName("origin_warehouse_id");
            e.Property(x => x.DestinationWarehouseId).HasColumnName("destination_warehouse_id");
            e.Property(x => x.DestinationAddress).HasColumnName("destination_address");
            e.Property(x => x.CargoWeightTon).HasColumnName("cargo_weight_ton");
            e.Property(x => x.CargoVolumeM3).HasColumnName("cargo_volume_m3");
            e.Property(x => x.CargoDescription).HasColumnName("cargo_description");
            e.Property(x => x.DistanceKm).HasColumnName("distance_km");
            e.Property(x => x.Status).HasColumnName("status");
            e.Property(x => x.Priority).HasColumnName("priority");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.PlannedDeliveryDate).HasColumnName("planned_delivery_date");
            e.Property(x => x.ActualDeliveryDate).HasColumnName("actual_delivery_date");
            e.Property(x => x.TotalCost).HasColumnName("total_cost");
            e.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
            e.Property(x => x.Notes).HasColumnName("notes");
            e.HasIndex(x => x.OrderNumber).IsUnique();

            e.HasOne(o => o.OriginWarehouse)
             .WithMany(w => w.OriginOrders)
             .HasForeignKey(o => o.OriginWarehouseId)
             .OnDelete(DeleteBehavior.SetNull);

            e.HasOne(o => o.DestinationWarehouse)
             .WithMany(w => w.DestinationOrders)
             .HasForeignKey(o => o.DestinationWarehouseId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // ── order_status_history ───────────────────────────────
        modelBuilder.Entity<OrderStatusHistory>(e =>
        {
            e.ToTable("order_status_history");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.OrderId).HasColumnName("order_id");
            e.Property(x => x.OldStatus).HasColumnName("old_status");
            e.Property(x => x.NewStatus).HasColumnName("new_status");
            e.Property(x => x.Comment).HasColumnName("comment");
            e.Property(x => x.ChangedAt).HasColumnName("changed_at");
            e.Property(x => x.ChangedByUserId).HasColumnName("changed_by_user_id");
        });

        // ── decision_records ───────────────────────────────────
        modelBuilder.Entity<DecisionRecord>(e =>
        {
            e.ToTable("decision_records");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.OrderId).HasColumnName("order_id");
            e.Property(x => x.SelectedVehicleId).HasColumnName("selected_vehicle_id");
            e.Property(x => x.CalculatedCost).HasColumnName("calculated_cost");
            e.Property(x => x.EstimatedTimeHours).HasColumnName("estimated_time_hours");
            e.Property(x => x.ReliabilityScore).HasColumnName("reliability_score");
            e.Property(x => x.RiskCoefficient).HasColumnName("risk_coefficient");
            e.Property(x => x.WeatherCondition).HasColumnName("weather_condition");
            e.Property(x => x.TrafficCondition).HasColumnName("traffic_condition");
            e.Property(x => x.Justification).HasColumnName("justification");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
        });

        // ── risk_settings ──────────────────────────────────────
        modelBuilder.Entity<RiskSettings>(e =>
        {
            e.ToTable("risk_settings");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.SettingKey).HasColumnName("setting_key");
            e.Property(x => x.Value).HasColumnName("value");
            e.Property(x => x.Description).HasColumnName("description");
            e.Property(x => x.Category).HasColumnName("category");
        });
    }
}
