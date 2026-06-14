namespace FloraManager.DTOs
{
    public class CreateCareProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Type { get; set; }
        public string? Dosage { get; set; }
        public string? Unit { get; set; }
        public decimal? PricePerUnit { get; set; }
    }
}