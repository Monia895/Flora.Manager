using FloraManager.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using IContainer = QuestPDF.Infrastructure.IContainer;

namespace FloraManager.Services.Reports
{
    public class CareScheduleReport : IDocument
    {
        private readonly Plant _plant;
        private readonly IEnumerable<CareTask> _tasks;

        public CareScheduleReport(Plant plant, IEnumerable<CareTask> tasks)
        {
            _plant = plant;
            _tasks = tasks;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header().Text($"Harmonogram pielęgnacji: {_plant.CommonName}")
                    .FontSize(20).Bold();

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
                        c.RelativeColumn(2);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Zadanie").Bold();
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Data").Bold();
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Status").Bold();
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Opiekun").Bold();
                    });

                    foreach (var task in _tasks.OrderBy(t => t.ScheduledDate))
                    {
                        table.Cell().Padding(5).Text(task.Title);
                        table.Cell().Padding(5).Text(task.ScheduledDate.ToString("dd.MM.yyyy"));
                        table.Cell().Padding(5).Text(task.Status.ToString());
                        table.Cell().Padding(5).Text(task.AssignedTo?.UserName ?? "-");
                    }
                });
            });
        }
    }
}
