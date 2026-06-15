using FloraManager.Data;
using FloraManager.DTOs;
using FloraManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/species")]
[ApiController]
public class SpeciesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public SpeciesApiController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _context.PlantSpecies.ToListAsync());

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePlantSpeciesDto dto)
    {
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

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePlantSpeciesDto dto)
    {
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

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var species = await _context.PlantSpecies.FindAsync(id);
        if (species == null) return NotFound();

        _context.PlantSpecies.Remove(species);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}