using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FloraManager.Models
{
    public class TaskProduct
    {
        public int CareTaskId { get; set; }
        public int CareProductId { get; set; }

        [ForeignKey("CareTaskId")]
        public CareTask CareTask { get; set; } = null!;

        [ForeignKey("CareProductId")]
        public CareProduct CareProduct { get; set; } = null!;

        public decimal? Quantity { get; set; }

        [MaxLength(20)]
        public string? Unit { get; set; }

        public decimal? Cost { get; set; }
    }
}