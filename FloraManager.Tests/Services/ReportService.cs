using FloraManager.Data;
using FloraManager.Models;
using FloraManager.Services;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

using Xunit;

namespace FloraManager.Tests.Services
{
    public class ReportServiceTests
    {
        private async Task<ApplicationDbContext> CreateInMemoryDbContextAsync()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new ApplicationDbContext(options);
            await context.Database.EnsureCreatedAsync();
            return context;
        }

        public ReportServiceTests()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        [Fact]
        public async Task GeneratePlantCardAsync_ShouldThrowException_WhenPlantDoesNotExist()
        {
            var context = await CreateInMemoryDbContextAsync();
            var reportService = new ReportService(context);
            int invalidPlantId = 999;

            var exception = await Assert.ThrowsAsync<Exception>(() =>
                reportService.GeneratePlantCardAsync(invalidPlantId));

            Assert.Equal($"Plant {invalidPlantId} not found", exception.Message);
        }

        [Fact]
        public async Task GeneratePlantCardAsync_ShouldReturnPdfBytes_WhenPlantExists()
        {
            var context = await CreateInMemoryDbContextAsync();

            var plant = new Plant
            {
                Id = 1,
                CommonName = "Monstera testowa",
                IsActive = true
            };
            context.Plants.Add(plant);
            await context.SaveChangesAsync();

            var reportService = new ReportService(context);

            var result = await reportService.GeneratePlantCardAsync(1);

            Assert.NotNull(result);
            Assert.True(result.Length > 0);
        }
    }
}