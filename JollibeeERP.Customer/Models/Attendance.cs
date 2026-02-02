using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JollibeeERP.Models
{
    [Table("attendance")]
    public class Attendance
    {
        [Key]
        [Column("attendance_id")]
        public int AttendanceId { get; set; }

        [Required]
        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [Required]
        [Column("date")]
        public DateTime Date { get; set; }

        [Column("time_in")]
        public TimeSpan? TimeIn { get; set; }

        [Column("time_out")]
        public TimeSpan? TimeOut { get; set; }

        [Column("hours_worked")]
        public decimal? HoursWorked { get; set; }

        [Required]
        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; } = string.Empty; // present, late, absent, on_leave

        [Column("notes")]
        public string? Notes { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; } = null!;
    }
}
