using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace I_Teamproject.Models
{
    public class Overtime
    {
        [Key]
        public int OvertimeId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public decimal Hours { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OvertimePay { get; set; }

        [StringLength(200)]
        public string Reason { get; set; } = "Active";

        [Required, StringLength(20)]
        public string Status { get; set; } = "Pending";

        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public Employee ? Employee { get; set; }
    }
}
