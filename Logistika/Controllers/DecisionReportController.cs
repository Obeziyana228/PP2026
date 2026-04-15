using System.Collections.Generic;
using System.Text;
using Logistika.Models.Dto;
using Logistika.Models.Entities;
using Logistika.Services;

namespace Logistika.Controllers;

/// <summary>Контроллер финального отчёта о принятом решении</summary>
public class DecisionReportController
{
    private readonly ExportService _exportService;

    public DecisionAlternativeDto? SelectedAlternative { get; private set; }
    public Order? Order { get; private set; }
    public List<DecisionAlternativeDto> AllAlternatives { get; private set; } = new();

    public DecisionReportController(ExportService exportService)
    {
        _exportService = exportService;
    }

    public void SetData(DecisionAlternativeDto selected, Order order, List<DecisionAlternativeDto> all)
    {
        SelectedAlternative = selected;
        Order = order;
        AllAlternatives = all;
    }

    /// <summary>Сформировать текстовое заключение DSS</summary>
    public string GenerateReportText()
    {
        if (SelectedAlternative == null || Order == null)
            return "Данные для отчёта не загружены";

        var sb = new StringBuilder();
        sb.AppendLine("═══════════════════════════════════════════════════════");
        sb.AppendLine("         ЗАКЛЮЧЕНИЕ СИСТЕМЫ ПОДДЕРЖКИ РЕШЕНИЙ");
        sb.AppendLine("═══════════════════════════════════════════════════════");
        sb.AppendLine();
        sb.AppendLine($"Заявка:          {Order.OrderNumber}");
        sb.AppendLine($"Клиент:          {Order.Client?.Name ?? "—"}");
        sb.AppendLine($"Маршрут:         {Order.OriginWarehouse?.Name ?? "Склад отправки"} → {Order.DestinationAddress}");
        sb.AppendLine($"Расстояние:      {Order.DistanceKm} км");
        sb.AppendLine($"Груз:            {Order.CargoWeightTon} т — {Order.CargoDescription}");
        sb.AppendLine($"Приоритет:       {MapPriority(Order.Priority)}");
        sb.AppendLine();
        sb.AppendLine("───────────────────────────────────────────────────────");
        sb.AppendLine("РЕКОМЕНДОВАННОЕ РЕШЕНИЕ:");
        sb.AppendLine("───────────────────────────────────────────────────────");
        sb.AppendLine($"ТС:              {SelectedAlternative.VehicleInfo}");
        sb.AppendLine($"Водитель:        {SelectedAlternative.DriverName}");
        sb.AppendLine($"Итоговая стоимость: {SelectedAlternative.TotalCost:N0} руб.");
        sb.AppendLine($"  — базовая:     {SelectedAlternative.BaseCost:N0} руб.");
        sb.AppendLine($"  — топливо:     {SelectedAlternative.FuelCost:N0} руб.");
        sb.AppendLine($"  — риски:       {SelectedAlternative.RiskSurcharge:N0} руб.");
        sb.AppendLine($"Время в пути:    ~{SelectedAlternative.EstimatedTimeHours:N1} ч.");
        sb.AppendLine($"Надёжность:      {SelectedAlternative.ReliabilityScore:P1}");
        sb.AppendLine($"Уровень риска:   {SelectedAlternative.RiskLevel}");
        sb.AppendLine($"Коэф. риска:     ×{SelectedAlternative.RiskCoefficient:N3}");
        sb.AppendLine();
        sb.AppendLine("ОБОСНОВАНИЕ:");
        sb.AppendLine(SelectedAlternative.Justification);
        sb.AppendLine();
        sb.AppendLine($"Рассмотрено альтернатив: {AllAlternatives.Count}");
        sb.AppendLine("───────────────────────────────────────────────────────");
        sb.AppendLine("СРАВНЕНИЕ АЛЬТЕРНАТИВ:");
        foreach (var alt in AllAlternatives)
        {
            var marker = alt.IsRecommended ? "✓" : " ";
            sb.AppendLine($"  [{marker}] {alt.VehicleInfo}");
            sb.AppendLine($"       Стоимость: {alt.TotalCost:N0} руб. | Время: {alt.EstimatedTimeHours:N1} ч. | Риск: {alt.RiskLevel}");
        }
        sb.AppendLine("═══════════════════════════════════════════════════════");

        return sb.ToString();
    }

    public void ExportToCsv(string filePath)
    {
        _exportService.ExportAlternativesToCsv(AllAlternatives, filePath);
    }

    private static string MapPriority(string p) => p switch
    {
        "urgent" => "Срочный",
        "high" => "Высокий",
        "low" => "Низкий",
        _ => "Обычный"
    };
}
