using System;
using System.Collections.Generic;

namespace Logistika.Models.Entities;

/// <summary>Заявка на перевозку груза</summary>
public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public int? VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }
    public int? OriginWarehouseId { get; set; }
    public Warehouse? OriginWarehouse { get; set; }
    public int? DestinationWarehouseId { get; set; }
    public Warehouse? DestinationWarehouse { get; set; }
    public string DestinationAddress { get; set; } = string.Empty;
    public decimal CargoWeightTon { get; set; }
    public decimal CargoVolumeM3 { get; set; }
    public string CargoDescription { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public string Status { get; set; } = "new"; // new | planned | in_progress | completed | cancelled
    public string Priority { get; set; } = "normal"; // low | normal | high | urgent
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PlannedDeliveryDate { get; set; }
    public DateTime? ActualDeliveryDate { get; set; }
    public decimal? TotalCost { get; set; }
    public int? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
    public string Notes { get; set; } = string.Empty;

    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();
    public ICollection<DecisionRecord> Decisions { get; set; } = new List<DecisionRecord>();
}
