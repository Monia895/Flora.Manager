using FloraManager.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using IContainer = QuestPDF.Infrastructure.IContainer;

namespace FloraManager.Services.Reports
{
    public class PlantCardReport : IDocument
    {
        private readonly Plant _plant;

        public PlantCardReport(Plant plant)
        {
            _plant = plant;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("FloraManager | ");
                    x.CurrentPageNumber();
                });
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text($"Karta rośliny: {_plant.CommonName}").FontSize(20).Bold();
                    col.Item().Text($"Wygenerowano: {DateTime.Now:dd.MM.yyyy}").FontSize(10).FontColor(Colors.Grey.Medium);
                });
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.Column(col =>
            {
                col.Spacing(10);
                col.Item().Text("Informacje ogólne").FontSize(16).Bold();
                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(2);
                        c.RelativeColumn(3);
                    });

                    void AddRow(string label, string? value)
                    {
                        table.Cell().Padding(5).Text(label).Bold();
                        table.Cell().Padding(5).Text(value ?? "-");
                    }

                    AddRow("Nazwa zwyczajowa:", _plant.CommonName);
                    AddRow("Nazwa łacińska:", _plant.LatinName);
                    AddRow("Gatunek:", _plant.PlantSpecies?.Name);
                    AddRow("Lokalizacja:", _plant.Location);
                    AddRow("Data zakupu:", _plant.PurchaseDate?.ToString("dd.MM.yyyy"));

                    string lightReq = _plant.PlantSpecies != null ? (int)_plant.PlantSpecies.LightRequirements switch
                    {
                        0 => "Pełne słońce",
                        1 => "Półcień",
                        2 => "Cień",
                        _ => "Brak danych"
                    } : "Brak danych";
                    AddRow("Wymagania świetlne:", lightReq);

                    string waterReq = _plant.PlantSpecies != null ? (int)_plant.PlantSpecies.WaterRequirements switch
                    {
                        0 => "Rzadko",
                        1 => "Umiarkowanie",
                        2 => "Często",
                        _ => "Brak danych"
                    } : "Brak danych";
                    AddRow("Wymagania wodne:", waterReq);

                    AddRow("Stan zdrowia:", _plant.HealthStatus);
                    AddRow("Opis:", _plant.Description);
                });
            });
        }
    }
}