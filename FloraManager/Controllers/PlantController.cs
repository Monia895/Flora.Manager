using FloraManager.Models;
using FloraManager.Services;
using Microsoft.AspNetCore.Mvc;
using FloraManager.DTOs;
using FloraManager.Mappers;
using Microsoft.AspNetCore.Authorization;

namespace FloraManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PlantsController : ControllerBase
    {
        private readonly IPlantService _plantService;
        private readonly PlantMapper _mapper;

        public PlantsController(IPlantService plantService, PlantMapper mapper)
        {
            _plantService = plantService;
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var plants = await _plantService.GetAllActivePlantsAsync();
            var dtos = plants.Select(p => _mapper.PlantToPlantDto(p));
            return Ok(dtos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var plant = await _plantService.GetPlantByIdAsync(id);
            return plant == null ? NotFound() : Ok(_mapper.PlantToPlantDto(plant));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Opiekun")]
        public async Task<IActionResult> Create([FromBody] CreatePlantDto newPlantDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            Plant plantToSave = _mapper.CreatePlantDtoToPlant(newPlantDto);

            await _plantService.AddPlantAsync(plantToSave);

            var resultDto = _mapper.PlantToPlantDto(plantToSave);

            return CreatedAtAction(nameof(GetAll), new { id = resultDto.Id }, resultDto);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Opiekun")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePlantDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingPlant = await _plantService.GetPlantByIdAsync(id);
            if (existingPlant == null)
            {
                return NotFound();
            }

            _mapper.UpdatePlantFromDto(updateDto, existingPlant);
            existingPlant.IsActive = true;
            await _plantService.UpdatePlantAsync(existingPlant);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingPlant = await _plantService.GetPlantByIdAsync(id);
            if (existingPlant == null)
            {
                return NotFound();
            }
            await _plantService.DeletePlantAsync(id);
            return NoContent();
        }

        [HttpGet("today")]
        [AllowAnonymous]
        public async Task<IActionResult> GetToday()
        {
            var plants = await _plantService.GetAllActivePlantsAsync();
            var dtos = plants.Select(p => _mapper.PlantToPlantDto(p));
            return Ok(dtos);
        }

    }
}