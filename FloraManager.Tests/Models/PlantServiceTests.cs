using FloraManager.Data;
using FloraManager.Models;
using FloraManager.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace FloraManager.Tests.Models
{
    public class PlantServiceTests
    {
        private async Task<ApplicationDbContext> GetDbContextAsync()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;

            var context = new ApplicationDbContext(options);
            await context.Database.EnsureCreatedAsync();
            return context;
        }

        [Fact]
        public async Task AddPlantAsync_ShouldSetDefaultHealthStatus_AndSaveToDb()
        {
            using var context = await GetDbContextAsync();
            var service = new PlantService(context);
            var plant = new Plant { CommonName = "Fikus", PlantSpeciesId = 1 };

            await service.AddPlantAsync(plant);

            var savedPlant = await context.Plants.FirstOrDefaultAsync();
            Assert.NotNull(savedPlant);
            Assert.Equal("Dobry", savedPlant.HealthStatus);
            Assert.True(savedPlant.IsActive);
        }

        [Fact]
        public async Task DeletePlantAsync_ShouldPerformSoftDelete()
        {

            using var context = await GetDbContextAsync();
            var plant = new Plant { Id = 1, CommonName = "Monstera", IsActive = true, PlantSpeciesId = 1 };
            context.Plants.Add(plant);
            await context.SaveChangesAsync();

            var service = new PlantService(context);

            await service.DeletePlantAsync(1);

            var deletedPlant = await context.Plants.FindAsync(1);
            Assert.NotNull(deletedPlant);
            Assert.False(deletedPlant.IsActive);
        }

        [Fact]
        public async Task GetAllActivePlantsAsync_ShouldReturnOnlyActivePlants()
        {
            using var context = await GetDbContextAsync();

            var testSpecies = new PlantSpecies { Id = 1, Name = "Gatunek testowy" };
            context.PlantSpecies.Add(testSpecies);

            context.Plants.AddRange(
                new Plant { Id = 1, CommonName = "A", IsActive = true, PlantSpeciesId = 1 },
                new Plant { Id = 2, CommonName = "B", IsActive = false, PlantSpeciesId = 1 },
                new Plant { Id = 3, CommonName = "C", IsActive = true, PlantSpeciesId = 1 }
            );
            await context.SaveChangesAsync();

            var service = new PlantService(context);

            var activePlants = await service.GetAllActivePlantsAsync();

            Assert.Equal(2, activePlants.Count());
            Assert.DoesNotContain(activePlants, p => p.CommonName == "B");
        }
    }
}