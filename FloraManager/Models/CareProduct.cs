using System.ComponentModel.DataAnnotations;

namespace FloraManager.Models
{
    public enum ProductType
    {
        Fertilizer,
        Pesticide,
        Fungicide,
        Soil,
        Other
    }

    public class CareProduct
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public ProductType Type { get; set; }

        [MaxLength(50)]
        public string? Dosage { get; set; }

        [MaxLength(20)]
        public string? Unit { get; set; }

        public decimal? PricePerUnit { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
