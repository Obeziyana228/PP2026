using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;
using Logistika.Models.Dto;
using Serilog;

namespace Logistika.Services;

/// <summary>Сервис экспорта данных в CSV</summary>
public class ExportService
{
    /// <summary>Экспортировать альтернативы DSS в CSV-файл</summary>
    public void ExportAlternativesToCsv(List<DecisionAlternativeDto> alternatives, string filePath)
    {
        var config = new CsvConfiguration(CultureInfo.GetCultureInfo("ru-RU"))
        {
            Delimiter = ";",
            HasHeaderRecord = true
        };

        using var writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8);
        using var csv = new CsvWriter(writer, config);

        // Заголовки на русском
        csv.WriteField("ТС");
        csv.WriteField("Водитель");
        csv.WriteField("Стоимость (руб)");
        csv.WriteField("Время (ч)");
        csv.WriteField("Надёжность");
        csv.WriteField("Коэф. риска");
        csv.WriteField("Уровень риска");
        csv.WriteField("Базовая стоимость");
        csv.WriteField("Топливо");
        csv.WriteField("Надбавка за риск");
        csv.WriteField("Рекомендован");
        csv.WriteField("Обоснование");
        csv.NextRecord();

        foreach (var alt in alternatives)
        {
            csv.WriteField(alt.VehicleInfo);
            csv.WriteField(alt.DriverName);
            csv.WriteField(alt.TotalCost);
            csv.WriteField(alt.EstimatedTimeHours);
            csv.WriteField(alt.ReliabilityScore);
            csv.WriteField(alt.RiskCoefficient);
            csv.WriteField(alt.RiskLevel);
            csv.WriteField(alt.BaseCost);
            csv.WriteField(alt.FuelCost);
            csv.WriteField(alt.RiskSurcharge);
            csv.WriteField(alt.IsRecommended ? "Да" : "Нет");
            csv.WriteField(alt.Justification);
            csv.NextRecord();
        }

        Log.Information("Экспорт: {Count} альтернатив сохранено в {Path}", alternatives.Count, filePath);
    }
}
