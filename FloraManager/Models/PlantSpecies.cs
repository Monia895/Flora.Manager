using System.ComponentModel.DataAnnotations;

namespace FloraManager.Models
{
    public class PlantSpecies
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? LatinName { get; set; }

        [Required]
        public LightRequirement LightRequirements { get; set; }

        [Required]
        public WaterRequirement WaterRequirements { get; set; }

        public string? DefaultImageUrl { get; set; }
    }
}