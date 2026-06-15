namespace FloraManager.DTOs
{
    public class CareTaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
    }

    public class CreateCareTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime ScheduledDate { get; set; }
        public int PlantId { get; set; }
    }

    public class UpdateTaskStatusDto
    {
        public int Status { get; set; }
    }
}