using FloraManager.Data;
using FloraManager.Models;
using FloraManager.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FloraManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CareTasksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CareTasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("plant/{plantId}")]
        public async Task<IActionResult> GetTasksForPlant(int plantId)
        {
            var tasks = await _context.CareTasks
                .Where(t => t.PlantId == plantId)
                .OrderBy(t => t.ScheduledDate)
                .Select(t => new CareTaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status.ToString(),
                    ScheduledDate = t.ScheduledDate
                })
                .ToListAsync();

            return Ok(tasks);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Opiekun")]
        public async Task<IActionResult> CreateTask([FromBody] CreateCareTaskDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var task = new CareTask
            {
                Title = dto.Title,
                Description = dto.Description,
                ScheduledDate = dto.ScheduledDate,
                PlantId = dto.PlantId,
                Status = FloraManager.Models.TaskStatus.Planned,
                AssignedToUserId = userId
            };

            _context.CareTasks.Add(task);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPut("{id}/complete")]
        [Authorize(Roles = "Admin,Opiekun")]
        public async Task<IActionResult> MarkTaskAsCompleted(int id)
        {
            var task = await _context.CareTasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            task.Status = FloraManager.Models.TaskStatus.Completed;
            task.CompletedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("upcoming")]
        [AllowAnonymous]
        public async Task<IActionResult> GetUpcoming()
        {
            var today = DateTime.Today;
            var upcoming = await _context.CareTasks
                .Include(t => t.Plant)
                .Where(t => t.ScheduledDate.Date >= today &&
                            t.Status == FloraManager.Models.TaskStatus.Planned)
                .OrderBy(t => t.ScheduledDate)
                .Select(t => new CareTaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status.ToString(),
                    ScheduledDate = t.ScheduledDate
                })
                .ToListAsync();

            return Ok(upcoming);
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin,Opiekun")]
        public async Task<IActionResult> ChangeTaskStatus(int id, [FromBody] UpdateTaskStatusDto dto)
        {
            var task = await _context.CareTasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            task.Status = (FloraManager.Models.TaskStatus)dto.Status;
            if (task.Status == FloraManager.Models.TaskStatus.Completed)
            {
                task.CompletedDate = DateTime.UtcNow;
            }
            else
            {
                task.CompletedDate = null;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}