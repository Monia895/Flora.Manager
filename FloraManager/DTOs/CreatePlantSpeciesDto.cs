namespace FloraManager.DTOs
{
    public class CreatePlantSpeciesDto
    {
        public string Name { get; set; } = string.Empty;
        public string? LatinName { get; set; }
        public string? LightRequirements { get; set; }
        public string? WaterRequirements { get; set; }
        public string? DefaultImageUrl { get; set; }
    }
}