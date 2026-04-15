using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Logistika.Controllers;
using Logistika.Infrastructure;
using Logistika.Models.Dto;

namespace Logistika.Views;

public partial class AlternativesView : Window
{
    private readonly AlternativesController _controller;

    public AlternativesView() : this(ServiceLocator.GetService<AlternativesController>()) { }

    public AlternativesView(AlternativesController controller)
    {
        InitializeComponent();
        _controller = controller;
        Loaded += (_, _) =>
        {
            GridAlternatives.ItemsSource = _controller.Alternatives;
            // Выбираем рекомендованный вариант
            foreach (var alt in _controller.Alternatives)
                if (alt.IsRecommended) { GridAlternatives.SelectedItem = alt; break; }
        };
    }

    private async void BtnApply_Click(object? sender, RoutedEventArgs e)
    {
        if (GridAlternatives.SelectedItem is not DecisionAlternativeDto selected)
        {
            TxtError.Text = "Выберите вариант для применения";
            TxtError.IsVisible = true;
            return;
        }

        TxtError.IsVisible = false;
        BtnApply.IsEnabled = false;

        var error = await _controller.ApplyAlternativeAsync(selected, "normal", "medium");
        BtnApply.IsEnabled = true;

        if (error != null)
        {
            TxtError.Text = error;
            TxtError.IsVisible = true;
            return;
        }

        TxtSuccess.Text = $"✅ Решение применено: {selected.VehicleInfo}";
        TxtSuccess.IsVisible = true;
    }

    private async void BtnExport_Click(object? sender, RoutedEventArgs e)
    {
        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Сохранить CSV",
            SuggestedFileName = "alternatives.csv",
            FileTypeChoices = new[] { new FilePickerFileType("CSV") { Patterns = new[] { "*.csv" } } }
        });

        if (file != null)
            _controller.ExportToCsv(file.Path.LocalPath);
    }

    private void BtnReport_Click(object? sender, RoutedEventArgs e)
    {
        var selected = GridAlternatives.SelectedItem as DecisionAlternativeDto
            ?? _controller.Alternatives.Find(a => a.IsRecommended);

        if (selected != null)
            _controller.OpenReport(selected, this);
    }
}
