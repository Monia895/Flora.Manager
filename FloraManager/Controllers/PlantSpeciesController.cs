using FloraManager.Data;
using FloraManager.DTOs;
using FloraManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FloraManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Opiekun")]
    public class PlantSpeciesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PlantSpeciesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePlantSpeciesDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var species = new PlantSpecies
            {
                Name = dto.Name,
                LatinName = dto.LatinName,
                LightRequirements = dto.LightRequirements,
                WaterRequirements = dto.WaterRequirements,
                DefaultImageUrl = dto.DefaultImageUrl // TO MUSI TU BYĆ
            };

            _context.PlantSpecies.Add(species);
            await _context.SaveChangesAsync();

            return Ok(species);
        }
    }
}