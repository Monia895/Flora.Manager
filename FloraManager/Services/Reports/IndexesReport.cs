using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using IContainer = QuestPDF.Infrastructure.IContainer;

namespace FloraManager.Services.Reports
{
    public class IndexInfo
    {
        public string TableName { get; set; } = string.Empty;
        public string IndexName { get; set; } = string.Empty;
        public string Column { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
    }

    public class IndexesReport : IDocument
    {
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
                    col.Item().Text("Raport – Indeksy bazy danych FloraManager")
                        .FontSize(18).Bold();
                    col.Item().Text($"Wygenerowano: {DateTime.Now:dd.MM.yyyy HH:mm}")
                        .FontSize(9).FontColor(Colors.Grey.Medium);
                });

                page.Content().Element(ComposeContent);

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("FloraManager | Indeksy | Strona ");
                    x.CurrentPageNumber();
                });
            });
        }

        private void ComposeContent(IContainer container)
        {
            var indexes = new List<IndexInfo>
            {
                new IndexInfo
                {
                    TableName = "Plants",
                    IndexName = "IX_Plants_CommonName",
                    Column = "CommonName",
                    Type = "Non-Unique, Non-Clustered",
                    Purpose = "Przyspiesza wyszukiwanie roślin po nazwie zwyczajowej"
                },
                new IndexInfo
                {
                    TableName = "CareTasks",
                    IndexName = "IX_CareTasks_ScheduledDate",
                    Column = "ScheduledDate",
                    Type = "Non-Unique, Non-Clustered",
                    Purpose = "Przyspiesza filtrowanie zadań po dacie wykonania"
                },
                new IndexInfo
                {
                    TableName = "CareTasks",
                    IndexName = "IX_CareTasks_PlantId",
                    Column = "PlantId",
                    Type = "Non-Unique, Non-Clustered",
                    Purpose = "Przyspiesza pobieranie zadań dla konkretnej rośliny"
                }
            };

            container.Column(col =>
            {
                col.Spacing(10);

                col.Item().Text("Opis").FontSize(13).Bold();
                col.Item().Text(
                    "W projekcie FloraManager zidentyfikowano najczęściej wykonywane zapytania SELECT " +
                    "i dodano indeksy nieklastrowane dla kluczowych kolumn. Poniżej przedstawiono " +
                    "zastosowane indeksy wraz z ich przeznaczeniem.")
                    .FontSize(10);

                col.Item().PaddingTop(10).Text("Zastosowane indeksy").FontSize(13).Bold();

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(2);
                        c.RelativeColumn(3);
                        c.RelativeColumn(2);
                        c.RelativeColumn(4);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Tabela").Bold();
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Nazwa indeksu").Bold();
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Kolumna").Bold();
                        header.Cell().Padding(5).Background(Colors.Green.Lighten3).Text("Przeznaczenie").Bold();
                    });

                    foreach (var index in indexes)
                    {
                        table.Cell().Padding(5).Text(index.TableName);
                        table.Cell().Padding(5).Text(index.IndexName);
                        table.Cell().Padding(5).Text(index.Column);
                        table.Cell().Padding(5).Text(index.Purpose);
                    }
                });

                col.Item().PaddingTop(10).Text("Wnioski").FontSize(13).Bold();
                col.Item().Text(
                    "Dodane indeksy nieklastrowane znacząco przyspieszają najczęściej wykonywane " +
                    "operacje w aplikacji. Indeks na CommonName eliminuje konieczność pełnego skanu " +
                    "tabeli Plants przy wyszukiwaniu. Indeksy na ScheduledDate i PlantId optymalizują " +
                    "zapytania w module zadań pielęgnacyjnych.")
                    .FontSize(10);
            });
        }
    }
}