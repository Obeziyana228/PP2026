using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Logistika.Controllers;
using Logistika.Infrastructure;

namespace Logistika.Views;

public partial class DecisionReportView : Window
{
    private readonly DecisionReportController _controller;

    public DecisionReportView() : this(ServiceLocator.GetService<DecisionReportController>()) { }

    public DecisionReportView(DecisionReportController controller)
    {
        InitializeComponent();
        _controller = controller;
        Loaded += (_, _) =>
        {
            TxtReport.Text = _controller.GenerateReportText();
        };
    }

    private async void BtnExport_Click(object? sender, RoutedEventArgs e)
    {
        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Сохранить CSV",
            SuggestedFileName = "decision_report.csv",
            FileTypeChoices = new[] { new FilePickerFileType("CSV") { Patterns = new[] { "*.csv" } } }
        });

        if (file != null)
            _controller.ExportToCsv(file.Path.LocalPath);
    }

    private void BtnClose_Click(object? sender, RoutedEventArgs e) => Close();
}
