namespace FloraManager.DTOs
{
    public class PlantDto
    {
        public int Id { get; set; }
        public string CommonName { get; set; } = string.Empty;
        public string? LatinName { get; set; }
        public string? Location { get; set; }
        public string? HealthStatus { get; set; }
        public string? ImageUrl { get; set; }
        public int PlantSpeciesId { get; set; }

        public DateTime? PurchaseDate { get; set; }
        public string? LightRequirements { get; set; }
        public string? WaterRequirements { get; set; }
        public string? PassportDocumentUrl { get; set; }
    }

    public class CreatePlantDto
    {
        public string CommonName { get; set; } = string.Empty;
        public int PlantSpeciesId { get; set; }
        public string? Location { get; set; }

        public DateTime? PurchaseDate { get; set; }
        public string? LightRequirements { get; set; }
        public string? WaterRequirements { get; set; }
        public string? HealthStatus { get; set; }
        public string? ImageUrl { get; set; }
        public string? PassportDocumentUrl { get; set; }
    }

    public class UpdatePlantDto
    {
        public string CommonName { get; set; } = string.Empty;
        public int PlantSpeciesId { get; set; }
        public string? Location { get; set; }

        public DateTime? PurchaseDate { get; set; }
        public string? LightRequirements { get; set; }
        public string? WaterRequirements { get; set; }
        public string? HealthStatus { get; set; }
        public string? ImageUrl { get; set; }
        public string? PassportDocumentUrl { get; set; }
    }
}