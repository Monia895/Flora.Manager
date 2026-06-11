using FloraManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
    }
}