using I_Teamproject.Models;
using Microsoft.EntityFrameworkCore;

namespace I_Teamproject.data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // HR
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        // Payroll
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Leave> Leaves { get; set; }
        public DbSet<Overtime> Overtimes { get; set; }
        public DbSet<Deduction> Deductions { get; set; }

        // Performance
        public DbSet<PerformanceMetric> PerformanceMetrics { get; set; }
        public DbSet<PerformanceScore> PerformanceScores { get; set; }

        // Workforce Management (WFM)
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<Schedules> Schedules { get; set; }
        public DbSet<AdherenceLog> AdherenceLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Department - Employee
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Employee - Salary
            modelBuilder.Entity<Salary>()
                .HasOne(s => s.Employee)
                .WithMany(e => e.Salaries)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Employee - Attendance
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Employee)
                .WithMany(e => e.Attendances)
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Employee - Leave
            modelBuilder.Entity<Leave>()
                .HasOne(l => l.Employee)
                .WithMany(e => e.Leaves)
                .HasForeignKey(l => l.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Employee - Overtime
            modelBuilder.Entity<Overtime>()
                .HasOne(o => o.Employee)
                .WithMany(e => e.Overtimes)
                .HasForeignKey(o => o.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Employee - Deduction
            modelBuilder.Entity<Deduction>()
                .HasOne(d => d.Employee)
                .WithMany(e => e.Deductions)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Employee - PerformanceScores
            modelBuilder.Entity<PerformanceScore>()
                .HasOne(ps => ps.Employee)
                .WithMany(e => e.PerformanceScore)
                .HasForeignKey(ps => ps.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // PerformanceScores - PerformanceMetrics
            modelBuilder.Entity<PerformanceScore>()
                .HasOne(ps => ps.PerformanceMetric)
                .WithMany()
                .HasForeignKey(ps => ps.MetricId)
                .OnDelete(DeleteBehavior.Cascade);

            // Employee - Schedules
            modelBuilder.Entity<Schedules>()
                .HasOne(s => s.Employee)
                .WithMany(e => e.Schedules)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Shift - Schedules
            modelBuilder.Entity<Schedules>()
                .HasOne(s => s.Shift)
                .WithMany(sh => sh.Schedules)
                .HasForeignKey(s => s.ShiftId)
                .OnDelete(DeleteBehavior.Cascade);

            // Employee - AdherenceLogs
            modelBuilder.Entity<AdherenceLog>()
                .HasOne(al => al.Employee)
                .WithMany(e => e.AdherenceLog)
                .HasForeignKey(al => al.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
