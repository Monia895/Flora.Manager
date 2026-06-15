using FloraManager.Models;

namespace FloraManager.DTOs
{
    public class CreatePlantSpeciesDto
    {
        public string Name { get; set; } = string.Empty;
        public string? LatinName { get; set; }
        public LightRequirement LightRequirements { get; set; }
        public WaterRequirement WaterRequirements { get; set; }
        public string? DefaultImageUrl { get; set; }
    }
}