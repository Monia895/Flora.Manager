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
                DefaultImageUrl = dto.DefaultImageUrl
            };

            _context.PlantSpecies.Add(species);
            await _context.SaveChangesAsync();

            return Ok(species);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePlantSpeciesDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var species = await _context.PlantSpecies.FindAsync(id);
            if (species == null)
            {
                return NotFound();
            }

            species.Name = dto.Name;
            species.LatinName = dto.LatinName;
            species.LightRequirements = dto.LightRequirements;
            species.WaterRequirements = dto.WaterRequirements;
            species.DefaultImageUrl = dto.DefaultImageUrl;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}