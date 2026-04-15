using System.Collections.Generic;

namespace Logistika.Models.Entities;

/// <summary>Склад компании</summary>
public class Warehouse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public decimal CapacityM3 { get; set; }
    public decimal OccupiedM3 { get; set; }
    public string ContactPhone { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<Order> OriginOrders { get; set; } = new List<Order>();
    public ICollection<Order> DestinationOrders { get; set; } = new List<Order>();
}
