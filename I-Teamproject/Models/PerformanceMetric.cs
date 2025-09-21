using System.ComponentModel.DataAnnotations;

namespace I_Teamproject.Models
{
    public class PerformanceMetric
    {
        [Key]
        public int MetricId { get; set; }

        [Required]
        [StringLength(100)]
        public string MetricName { get; set; } = string.Empty;
    }
}
