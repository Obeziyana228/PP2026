using System;

namespace Logistika.Models.Entities;

/// <summary>Запись о принятом решении DSS для заявки</summary>
public class DecisionRecord
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int? SelectedVehicleId { get; set; }
    public Vehicle? SelectedVehicle { get; set; }
    public decimal CalculatedCost { get; set; }
    public decimal EstimatedTimeHours { get; set; }
    public decimal ReliabilityScore { get; set; }
    public decimal RiskCoefficient { get; set; }
    public string WeatherCondition { get; set; } = "normal";
    public string TrafficCondition { get; set; } = "normal";
    public string Justification { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
}
