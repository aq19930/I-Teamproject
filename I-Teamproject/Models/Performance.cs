using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace I_Teamproject.Models
{
    public class Performance
    {
        [Key]
        public int PerformanceId { get; set; }

        public int Matric1 { get; set; }
        public int Matric2 { get; set; }
        public int Matric3 { get; set; }
        public int Matric4 { get; set; }

        // تاريخ التقييم (اختياري لكنه مهم)
        public DateTime EvaluationDate { get; set; } = DateTime.Now;

        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public Employee ?Employee { get; set; }
    }
}
