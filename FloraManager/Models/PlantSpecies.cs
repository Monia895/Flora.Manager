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

        [MaxLength(50)]
        public string? LightRequirements { get; set; }

        [MaxLength(50)]
        public string? WaterRequirements { get; set; }

        public string? DefaultImageUrl { get; set; }
    }
}