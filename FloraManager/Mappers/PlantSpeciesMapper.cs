using FloraManager.DTOs;
using FloraManager.Models;
using Riok.Mapperly.Abstractions;

namespace FloraManager.Mappers
{
    [Mapper]
    public partial class PlantSpeciesMapper
    {
        public partial PlantSpecies CreateDtoToPlantSpecies(CreatePlantSpeciesDto dto);

        public partial void UpdatePlantSpeciesFromDto(UpdatePlantSpeciesDto dto, PlantSpecies plantSpecies);
    }
}