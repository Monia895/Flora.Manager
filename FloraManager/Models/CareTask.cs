using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FloraManager.Data;

namespace FloraManager.Models
{
    public enum TaskStatus
    {
        Planned,
        InProgress,
        Completed,
        Skipped
    }

    public class CareTask
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public TaskStatus Status { get; set; } = TaskStatus.Planned;

        public DateTime ScheduledDate { get; set; }

        public DateTime? CompletedDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Klucz obcy do Plant
        [Required]
        public int PlantId { get; set; }

        [ForeignKey("PlantId")]
        public Plant Plant { get; set; } = null!;

        // Klucz obcy do użytkownika
        public string? AssignedToUserId { get; set; }

        [ForeignKey("AssignedToUserId")]
        public ApplicationUser? AssignedTo { get; set; }

        // Nawigacja
        public ICollection<TaskProduct> TaskProducts { get; set; } = new List<TaskProduct>();

    }
}
