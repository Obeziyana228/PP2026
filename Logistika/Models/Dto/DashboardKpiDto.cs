namespace Logistika.Models.Dto;

/// <summary>DTO для KPI на главной панели</summary>
public class DashboardKpiDto
{
    public int TotalOrdersThisMonth { get; set; }
    public int ActiveOrders { get; set; }
    public int AvailableVehicles { get; set; }
    public int TotalVehicles { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public decimal AverageDeliveryTimeHours { get; set; }
    public int CompletedOrdersThisMonth { get; set; }
    public int CancelledOrdersThisMonth { get; set; }
    public int TotalClients { get; set; }
    public int NewClientsThisMonth { get; set; }
}
