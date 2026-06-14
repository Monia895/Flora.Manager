using FloraManager.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using IContainer = QuestPDF.Infrastructure.IContainer;

namespace FloraManager.Services.Reports
{
    public class UpcomingTasksReport : IDocument
    {
        private readonly IEnumerable<CareTask> _tasks;
        private readonly DateTime _date;

        public UpcomingTasksReport(IEnumerable<CareTask> tasks, DateTime date)
        {
            _tasks = tasks;
            _date = date;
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
                    col.Item().Text("Nadchodzące zadania pielęgnacyjne")
                        .FontSize(20).Bold();
                    col.Item().Text($"Na dzień: {_date:dd.MM.yyyy}")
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

                if (!_tasks.Any())
                {
                    col.Item().Text("Brak zaplanowanych zadań na jutro.")
                        .FontColor(Colors.Grey.Medium);
                    return;
                }

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(3);
                        c.RelativeColumn(3);
                        c.RelativeColumn(2);
                        c.RelativeColumn(2);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Zadanie").Bold();
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Roślina").Bold();
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Data").Bold();
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Opiekun").Bold();
                    });

                    foreach (var task in _tasks.OrderBy(t => t.ScheduledDate))
                    {
                        table.Cell().Padding(5).Text(task.Title);
                        table.Cell().Padding(5).Text(task.Plant?.CommonName ?? "-");
                        table.Cell().Padding(5).Text(task.ScheduledDate.ToString("dd.MM.yyyy"));
                        table.Cell().Padding(5).Text(task.AssignedTo?.UserName ?? "-");
                    }
                });
            });
        }
    }
}