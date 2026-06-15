using FloraManager.DTOs;
using FloraManager.Models;
using Riok.Mapperly.Abstractions;

namespace FloraManager.Mappers
{
    [Mapper]
    public partial class PlantMapper
    {
        [MapProperty("PlantSpecies.LatinName", "LatinName")]
        [MapProperty("PlantSpecies.LightRequirements", "LightRequirements")]
        [MapProperty("PlantSpecies.WaterRequirements", "WaterRequirements")]
        public partial PlantDto PlantToPlantDto(Plant plant);

        public partial Plant CreatePlantDtoToPlant(CreatePlantDto createPlantDto);
        public partial void UpdatePlantFromDto(UpdatePlantDto dto, Plant plant);
    }
}