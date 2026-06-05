using Microsoft.AspNetCore.Mvc;
using FloraManager.Data;
using Microsoft.EntityFrameworkCore;

[Route("api/species")]
[ApiController]
public class SpeciesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public SpeciesApiController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _context.PlantSpecies.ToListAsync());
}