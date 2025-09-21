using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace I_Teamproject.Models
{
    public class Leave
    {
        [Key]
        public int LeaveId { get; set; }

        [Required, StringLength(50)]
        public string LeaveType { get; set; } = "Active";

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Pending";

        [StringLength(250)]
        public string ManagerComment { get; set; } = "Active";

        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
    }
}
