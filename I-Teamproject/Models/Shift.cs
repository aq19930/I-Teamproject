using System.ComponentModel.DataAnnotations;

namespace I_Teamproject.Models
{
    public class Shift
    {
        [Key]
        public int ShiftId { get; set; }
        public string ShiftName { get; set; } = string.Empty;   // Morning, Evening, Night
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public ICollection<Schedules>? Schedules { get; set; }
    }
}
