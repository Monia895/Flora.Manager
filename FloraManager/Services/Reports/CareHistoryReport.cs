using FloraManager.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using IContainer = QuestPDF.Infrastructure.IContainer;

namespace FloraManager.Services.Reports
{
    public class CareHistoryReport : IDocument
    {
        private readonly Plant _plant;
        private readonly IEnumerable<CareTask> _completedTasks;

        public CareHistoryReport(Plant plant, IEnumerable<CareTask> completedTasks)
        {
            _plant = plant;
            _completedTasks = completedTasks;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header().Column(col =>
                {
                    col.Item().Text($"Historia zabiegów: {_plant.CommonName}")
                        .FontSize(20).Bold();
                    col.Item().Text($"Wygenerowano: {DateTime.Now:dd.MM.yyyy}")
                        .FontSize(10).FontColor(Colors.Grey.Medium);
                });

                page.Content().Element(ComposeContent);

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("FloraManager | ");
                    x.CurrentPageNumber();
                });
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.Column(col =>
            {
                col.Spacing(5);

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(3);
                        c.RelativeColumn(2);
                        c.RelativeColumn(2);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Zabieg").Bold();
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Data wykonania").Bold();
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Opiekun").Bold();
                    });

                    foreach (var task in _completedTasks.OrderByDescending(t => t.CompletedDate))
                    {
                        table.Cell().Padding(5).Text(task.Title);
                        table.Cell().Padding(5).Text(task.CompletedDate?.ToString("dd.MM.yyyy") ?? "-");
                        table.Cell().Padding(5).Text(task.AssignedTo?.UserName ?? "-");
                    }
                });
            });
        }
    }
}