using System;
using System.Collections.Generic;

namespace Logistika.Models.Entities;

/// <summary>Транспортное средство автопарка</summary>
public class Vehicle
{
    public int Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Type { get; set; } = "truck"; // truck | van | refrigerator | tanker
    public decimal LoadCapacityTon { get; set; }
    public decimal FuelConsumptionPer100Km { get; set; }
    public decimal TariffPerKm { get; set; }
    public string Status { get; set; } = "available"; // available | on_route | maintenance
    public DateTime LastMaintenanceDate { get; set; }
    public int? DriverId { get; set; }
    public Driver? Driver { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
