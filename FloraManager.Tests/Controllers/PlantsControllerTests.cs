using FloraManager.Controllers;
using FloraManager.DTOs;
using FloraManager.Mappers;
using FloraManager.Models;
using FloraManager.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace FloraManager.Tests.Controllers
{
    public class PlantsControllerTests
    {
        private readonly Mock<IPlantService> _mockService;
        private readonly PlantMapper _mapper;
        private readonly PlantsController _controller;

        public PlantsControllerTests()
        {
            _mockService = new Mock<IPlantService>();
            _mapper = new PlantMapper();
            _controller = new PlantsController(_mockService.Object, _mapper);
        }

        [Fact]
        public async Task GetById_ReturnsOkResult_WhenPlantExists()
        {
            var mockPlant = new Plant { Id = 1, CommonName = "Paprotka", IsActive = true };
            _mockService.Setup(s => s.GetPlantByIdAsync(1)).ReturnsAsync(mockPlant);

            var result = await _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var dto = Assert.IsType<PlantDto>(okResult.Value);
            Assert.Equal("Paprotka", dto.CommonName);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenPlantDoesNotExist()
        {
            _mockService.Setup(s => s.GetPlantByIdAsync(99)).ReturnsAsync((Plant?)null);

            var result = await _controller.GetById(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenSuccessful()
        {
            var mockPlant = new Plant { Id = 1 };
            _mockService.Setup(s => s.GetPlantByIdAsync(1)).ReturnsAsync(mockPlant);
            _mockService.Setup(s => s.DeletePlantAsync(1)).Returns(Task.CompletedTask);

            var result = await _controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }
    }
}