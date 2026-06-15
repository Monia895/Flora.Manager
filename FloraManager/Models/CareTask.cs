using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FloraManager.Data;

namespace FloraManager.Models
{
    public enum TaskStatus
    {
        Planned = 0,
        InProgress = 1,
        Completed = 2,
        Skipped = 3,
        Cancelled = 4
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

        [Required]
        public int PlantId { get; set; }

        [ForeignKey("PlantId")]
        public Plant Plant { get; set; } = null!;

        public string? AssignedToUserId { get; set; }

        [ForeignKey("AssignedToUserId")]
        public ApplicationUser? AssignedTo { get; set; }

        public ICollection<TaskProduct> TaskProducts { get; set; } = new List<TaskProduct>();

    }
}
