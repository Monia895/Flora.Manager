using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FloraManager.Models
{
    public class ObservationNote
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(50)]
        public string? GrowthRate { get; set; }

        public bool HasNewLeaves { get; set; } = false;

        public bool HasDiseaseSymptoms { get; set; } = false;

        [MaxLength(500)]
        public string? DiseaseDescription { get; set; }

        // Klucz obcy do Plant
        [Required]
        public int PlantId { get; set; }

        [ForeignKey("PlantId")]
        public Plant Plant { get; set; } = null!;
    }
}
