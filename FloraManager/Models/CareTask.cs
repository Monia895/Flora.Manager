using System.ComponentModel.DataAnnotations;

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

        [MaxLength(100)]
        public string? AssignedTo { get; set; }
    }
}
