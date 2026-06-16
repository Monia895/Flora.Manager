using FloraManager.Controllers;
using FloraManager.Data;
using FloraManager.DTOs;
using FloraManager.Models;
using FloraManager.Mappers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace FloraManager.Tests.Controllers
{
    public class CareTasksControllerTests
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

        private CareTasksController CreateControllerWithUser(ApplicationDbContext context, string userId)
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId)
            }, "mock"));

            var mapper = new CareTaskMapper();

            return new CareTasksController(context, mapper)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = user }
                }
            };
        }

        [Fact]
        public async Task GetTasksForPlant_ShouldReturnOk_WithTasksList()
        {
            using var context = await GetDbContextAsync();
            context.CareTasks.Add(new CareTask { Id = 1, PlantId = 5, Title = "Podlewanie", Status = FloraManager.Models.TaskStatus.Planned });
            await context.SaveChangesAsync();

            var mapper = new CareTaskMapper();
            var controller = new CareTasksController(context, mapper);

            var result = await controller.GetTasksForPlant(5);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var tasks = Assert.IsAssignableFrom<IEnumerable<CareTaskDto>>(okResult.Value);
            Assert.Single(tasks);
        }

        [Fact]
        public async Task CreateTask_ShouldReturnOk_AndSaveToDb()
        {
            using var context = await GetDbContextAsync();
            var controller = CreateControllerWithUser(context, "user-123");
            var dto = new CreateCareTaskDto { Title = "Nawożenie", PlantId = 1, ScheduledDate = DateTime.Now };

            var result = await controller.CreateTask(dto);

            Assert.IsType<OkResult>(result);
            var savedTask = await context.CareTasks.FirstOrDefaultAsync();
            Assert.NotNull(savedTask);
            Assert.Equal("user-123", savedTask.AssignedToUserId);
        }
    }
}