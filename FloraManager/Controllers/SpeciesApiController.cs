using FloraManager.Data;
using FloraManager.DTOs;
using FloraManager.Models;
using FloraManager.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FloraManager.Controllers
{
    [Route("api/species")]
    [ApiController]
    [Authorize(Roles = "Admin,Opiekun")]
    public class SpeciesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly PlantSpeciesMapper _mapper;

        public SpeciesApiController(ApplicationDbContext context, PlantSpeciesMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get()
        {
            var species = await _context.PlantSpecies.ToListAsync();
            return Ok(species);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePlantSpeciesDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var species = _mapper.CreateDtoToPlantSpecies(dto);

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

            _mapper.UpdatePlantSpeciesFromDto(dto, species);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var species = await _context.PlantSpecies.FindAsync(id);
            if (species == null)
            {
                return NotFound();
            }

            _context.PlantSpecies.Remove(species);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}