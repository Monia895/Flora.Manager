using FloraManager.Data;
using FloraManager.Services.Reports;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;

namespace FloraManager.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<byte[]> GeneratePlantCardAsync(int plantId)
        {
            var plant = await _context.Plants
                .FirstOrDefaultAsync(p => p.Id == plantId)
                ?? throw new Exception($"Plant {plantId} not found");

            return Document.Create(container =>
                new PlantCardReport(plant).Compose(container)).GeneratePdf();
        }

        public async Task<byte[]> GenerateCareScheduleAsync(int plantId)
        {
            var plant = await _context.Plants
                .FirstOrDefaultAsync(p => p.Id == plantId)
                ?? throw new Exception($"Plant {plantId} not found");

            var tasks = await _context.CareTasks
                .Include(t => t.AssignedTo)
                .Where(t => t.PlantId == plantId)
                .ToListAsync();

            return Document.Create(container =>
                new CareScheduleReport(plant, tasks).Compose(container)).GeneratePdf();
        }

        public async Task<byte[]> GenerateCareHistoryAsync(int plantId)
        {
            var plant = await _context.Plants
                .FirstOrDefaultAsync(p => p.Id == plantId)
                ?? throw new Exception($"Plant {plantId} not found");

            var completedTasks = await _context.CareTasks
                .Include(t => t.AssignedTo)
                .Where(t => t.PlantId == plantId && t.Status == Models.TaskStatus.Completed)
                .ToListAsync();

            return Document.Create(container =>
                new CareHistoryReport(plant, completedTasks).Compose(container)).GeneratePdf();
        }
    }
}
