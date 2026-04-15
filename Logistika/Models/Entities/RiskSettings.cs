namespace Logistika.Models.Entities;

/// <summary>Настройки коэффициентов рисков для DSS</summary>
public class RiskSettings
{
    public int Id { get; set; }
    public string SettingKey { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // weather | traffic | urgency | fuel
}
