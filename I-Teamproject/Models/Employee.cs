using I_Teamproject.Models;
using System.ComponentModel.DataAnnotations;

namespace I_Teamproject.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required, StringLength(10)]
        public string NationalIdentity { get; set; } = "Active";

        [Required, StringLength(50)]
        public string FirstName { get; set; } = "Active";

        [StringLength(50)]
        public string MiddleName { get; set; } = "Active";

        [Required, StringLength(50)]
        public string LastName { get; set; } = "Active";

        [Required, EmailAddress]
        public string Email { get; set; } = "Active";

        [StringLength(15)]
        public string PhoneNumber { get; set; } = "Active";

        [StringLength(100)]
        public string Position { get; set; } = "Active";

        [Required]
        public DateTime DateOfHire { get; set; }

        public DateTime? EndDate { get; set; }

        // علاقات
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public ICollection<Performance> Performances { get; set; } = new List<Performance>();
        public ICollection<Salary> Salaries { get; set; } = new List<Salary>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Leave> Leaves { get; set; } = new List<Leave>();
        public ICollection<Overtime> Overtimes { get; set; } = new List<Overtime>();
        public ICollection<Deduction> Deductions { get; set; } = new List<Deduction>();
        public ICollection<Schedules> Schedules { get; set; } = new List<Schedules>();
        public ICollection<PerformanceScore> PerformanceScore { get; set; } = new List<PerformanceScore>();
        public ICollection<AdherenceLog> AdherenceLog { get; set; } = new List<AdherenceLog>();

    }
}
