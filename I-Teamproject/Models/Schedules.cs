using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace I_Teamproject.Models
{
    public class Schedules
    {
        [Key]
        public int ScheduleId { get; set; }

        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        [ForeignKey("Shift")]
        public int ShiftId { get; set; }
        public Shift? Shift { get; set; }

        public DateTime ScheduleDate { get; set; }
        public string Status { get; set; } = "Assigned";  
    }
}
