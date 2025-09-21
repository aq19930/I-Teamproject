using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace I_Teamproject.Models
{
    public class AdherenceLog
    {
        [Key]
        public int AdherenceId { get; set; }

        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public DateTime ScheduledCheckIn { get; set; }
        public DateTime ScheduledCheckOut { get; set; }

        public DateTime? ActualCheckIn { get; set; }
        public DateTime? ActualCheckOut { get; set; }

        public double AdherencePercentage { get; set; }
    }
}
