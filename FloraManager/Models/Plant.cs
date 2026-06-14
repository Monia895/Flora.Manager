using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FloraManager.Models
{
    public class Plant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string CommonName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? LatinName { get; set; }

        [Required]
        public int PlantSpeciesId { get; set; }
        [ForeignKey("PlantSpeciesId")]
        public PlantSpecies? PlantSpecies { get; set; }

        [MaxLength(100)]
        public string? Location { get; set; }

        public DateTime? PurchaseDate { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string? LightRequirements { get; set; }

        [MaxLength(50)]
        public string? WaterRequirements { get; set; }

        [MaxLength(50)]
        public string? HealthStatus { get; set; }

        public string? ImageUrl { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
        public string? PassportDocumentUrl { get; set; }

        public bool IsActive { get; set; } = true;
        public ICollection<CareTask> CareTasks { get; set; } = new List<CareTask>();
        public ICollection<ObservationNote> ObservationNotes { get; set; } = new List<ObservationNote>();
    }
}
