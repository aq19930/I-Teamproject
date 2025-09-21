using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace I_Teamproject.Models
{
    public class PerformanceScore
    {
        [Key]
        public int PerformanceScoreId { get; set; }

        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        [ForeignKey("PerformanceMetric")]
        public int MetricId { get; set; }
        public PerformanceMetric? PerformanceMetric { get; set; }

        public int Score { get; set; }

        public DateTime EvaluationDate { get; set; } = DateTime.Now;
    }
}
