using FloraManager.Services;
using FloraManager.Services.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;

namespace FloraManager.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }

        public async Task<IActionResult> PlantCard(int plantId)
        {
            var pdf = await _reportService.GeneratePlantCardAsync(plantId);
            return File(pdf, "application/pdf", $"plant-card-{plantId}.pdf");
        }

        public async Task<IActionResult> CareSchedule(int plantId)
        {
            var pdf = await _reportService.GenerateCareScheduleAsync(plantId);
            return File(pdf, "application/pdf", $"care-schedule-{plantId}.pdf");
        }

        public async Task<IActionResult> CareHistory(int plantId)
        {
            var pdf = await _reportService.GenerateCareHistoryAsync(plantId);
            return File(pdf, "application/pdf", $"care-history-{plantId}.pdf");
        }

        [AllowAnonymous]
        public IActionResult SqlProfilerReport()
        {
            var queries = new List<SqlQueryInfo>
            {
                new SqlQueryInfo
                {
                    EventClass = "RPC:Completed",
                    TextData = "exec sp_executesql N'SELECT TOP(1) [p].[Id], [p].[CommonName], [p].[IsActive] FROM [Plants] AS [p]'",
                    ApplicationName = "EFCore/10.0",
                    StartTime = DateTime.Now
                },
                new SqlQueryInfo
                {
                    EventClass = "RPC:Completed",
                    TextData = "exec sp_executesql N'SELECT [c].[Id], [c].[Title], [c].[ScheduledDate], [c].[Status] FROM [CareTasks] AS [c] WHERE [c].[Status] = 0'",
                    ApplicationName = "EFCore/10.0",
                    StartTime = DateTime.Now
                }
            };

            var pdf = Document.Create(container =>
                    new SqlProfilerReport(queries, "GET /api/plants/today, GET /api/caretasks/upcoming")
                        .Compose(container))
                .GeneratePdf();

            return File(pdf, "application/pdf", "raport-sql-profiler.pdf");
        }

        [AllowAnonymous]
        public IActionResult IndexesReport()
        {
            var pdf = Document.Create(container =>
                    new IndexesReport().Compose(container))
                .GeneratePdf();

            return File(pdf, "application/pdf", "raport-indeksy.pdf");
        }
    }
}