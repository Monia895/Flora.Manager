using FloraManager.Controllers;
using FloraManager.Data;
using FloraManager.DTOs;
using FloraManager.Models;
using FloraManager.Mappers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Xunit;

namespace FloraManager.Tests.Controllers
{
    public class SpeciesApiControllerTests
    {
        private async Task<ApplicationDbContext> GetDbContextAsync()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new ApplicationDbContext(options);
            await context.Database.EnsureCreatedAsync();
            return context;
        }

        [Fact]
        public async Task Create_ShouldReturnOk_WithCreatedSpecies()
        {
            using var context = await GetDbContextAsync();
            var mapper = new PlantSpeciesMapper();
            var controller = new SpeciesApiController(context, mapper);

            var dto = new CreatePlantSpeciesDto { Name = "Monstera", LatinName = "Monstera deliciosa" };

            var result = await controller.Create(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var createdSpecies = Assert.IsType<PlantSpecies>(okResult.Value);
            Assert.Equal("Monstera deliciosa", createdSpecies.LatinName);
        }

        [Fact]
        public async Task Update_ShouldReturnNotFound_WhenSpeciesDoesNotExist()
        {
            using var context = await GetDbContextAsync();
            var mapper = new PlantSpeciesMapper();
            var controller = new SpeciesApiController(context, mapper);

            var dto = new UpdatePlantSpeciesDto { Name = "Test" };

            var result = await controller.Update(999, dto);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}