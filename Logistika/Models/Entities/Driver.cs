using System;
using System.Collections.Generic;

namespace Logistika.Models.Entities;

/// <summary>Водитель транспортного средства</summary>
public class Driver
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Status { get; set; } = "available"; // available | on_route | vacation | sick
    public DateTime HiredAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
