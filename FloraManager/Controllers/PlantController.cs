using FloraManager.Models;
using FloraManager.Services;
using Microsoft.AspNetCore.Mvc;
using FloraManager.DTOs;
using FloraManager.Mappers;
//using Microsoft.AspNetCore.Authorization;

namespace FloraManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class PlantsController : ControllerBase
    {
        private readonly IPlantService _plantService;
        private readonly PlantMapper _mapper;

        public PlantsController(IPlantService plantService)
        {
            _plantService = plantService;
            _mapper = new PlantMapper();
        }

        [HttpGet]
        //[AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var plants = await _plantService.GetAllActivePlantsAsync();
            var dtos = plants.Select(p => _mapper.PlantToPlantDto(p));
            return Ok(dtos);
        }

        [HttpPost]
        //[Authorize(Roles = "Admin, Opiekun")]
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

        [HttpPut("{id}")]
        //[Authorize(Roles = "Opiekun")]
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
            await _plantService.UpdatePlantAsync(existingPlant);
            return NoContent();
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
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
    }
}