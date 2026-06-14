using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.ComponentModel;
using QuestPDF.Infrastructure;
using IContainer = QuestPDF.Infrastructure.IContainer;

namespace FloraManager.Services.Reports
{
    public class SqlQueryInfo
    {
        public string EventClass { get; set; } = string.Empty;
        public string TextData { get; set; } = string.Empty;
        public string ApplicationName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
    }

    public class SqlProfilerReport : IDocument
    {
        private readonly IEnumerable<SqlQueryInfo> _queries;
        private readonly string _endpoint;

        public SqlProfilerReport(IEnumerable<SqlQueryInfo> queries, string endpoint)
        {
            _queries = queries;
            _endpoint = endpoint;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text("Raport SQL Profiler – FloraManager")
                        .FontSize(18).Bold();
                    col.Item().Text($"Endpoint: {_endpoint}")
                        .FontSize(11).FontColor(Colors.Grey.Darken1);
                    col.Item().Text($"Wygenerowano: {DateTime.Now:dd.MM.yyyy HH:mm}")
                        .FontSize(9).FontColor(Colors.Grey.Medium);
                });

                page.Content().Element(ComposeContent);

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("FloraManager | SQL Profiler | Strona ");
                    x.CurrentPageNumber();
                });
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.Column(col =>
            {
                col.Spacing(8);

                col.Item().Text("Opis")
                    .FontSize(13).Bold();

                col.Item().Text(
                    "Poniższy raport przedstawia zapytania SQL przechwycone przez SQL Server Profiler " +
                    "podczas wywołania endpointu API. Zapytania są generowane automatycznie przez " +
                    "Entity Framework Core 10 w odpowiedzi na żądania HTTP.")
                    .FontSize(10);

                col.Item().PaddingTop(10).Text("Przechwycone zapytania SQL")
                    .FontSize(13).Bold();

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(2);
                        c.RelativeColumn(5);
                        c.RelativeColumn(2);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Padding(5)
                            .Background(Colors.Green.Lighten3)
                            .Text("Zdarzenie").Bold();
                        header.Cell().Padding(5)
                            .Background(Colors.Green.Lighten3)
                            .Text("Zapytanie SQL").Bold();
                        header.Cell().Padding(5)
                            .Background(Colors.Green.Lighten3)
                            .Text("Czas").Bold();
                    });

                    foreach (var query in _queries)
                    {
                        table.Cell().Padding(5).Text(query.EventClass);
                        table.Cell().Padding(5).Text(query.TextData);
                        table.Cell().Padding(5).Text(query.StartTime.ToString("HH:mm:ss"));
                    }
                });

                col.Item().PaddingTop(10).Text("Wnioski")
                    .FontSize(13).Bold();

                col.Item().Text(
                    "EF Core generuje zapytania SELECT z parametryzacją (sp_executesql), " +
                    "co zapobiega SQL Injection. Zapytania są optymalne dla prezentowanych danych. " +
                    "W kolejnym etapie zostaną dodane indeksy dla najczęściej używanych kolumn.")
                    .FontSize(10);
            });
        }
    }
}
