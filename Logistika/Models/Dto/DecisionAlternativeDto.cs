namespace Logistika.Models.Dto;

/// <summary>DTO для одного варианта решения DSS (альтернатива маршрута/ТС)</summary>
public class DecisionAlternativeDto
{
    public int VehicleId { get; set; }
    public string VehicleInfo { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public decimal EstimatedTimeHours { get; set; }
    public decimal ReliabilityScore { get; set; } // 0..1
    public decimal RiskCoefficient { get; set; }
    public string RiskLevel { get; set; } = string.Empty; // Низкий | Средний | Высокий
    public bool IsRecommended { get; set; }
    public string Justification { get; set; } = string.Empty;

    // Детализация стоимости
    public decimal BaseCost { get; set; }
    public decimal FuelCost { get; set; }
    public decimal RiskSurcharge { get; set; }
}
