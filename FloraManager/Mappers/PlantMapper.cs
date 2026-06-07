using FloraManager.DTOs;
using FloraManager.Models;
using Riok.Mapperly.Abstractions;

namespace FloraManager.Mappers
{
    [Mapper]
    public partial class PlantMapper
    {
        public partial PlantDto PlantToPlantDto(Plant plant);
        public partial Plant CreatePlantDtoToPlant(CreatePlantDto createPlantDto);
        public partial void UpdatePlantFromDto(UpdatePlantDto dto, Plant plant);
    }
}