using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JollibeeERP.Models
{
    [Table("schedules")]
    public class Schedule
    {
        [Key]
        [Column("schedule_id")]
        public int ScheduleId { get; set; }

        [Required]
        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [Required]
        [Column("date")]
        public DateTime Date { get; set; }

        [Required]
        [Column("shift_start")]
        public TimeSpan ShiftStart { get; set; }

        [Required]
        [Column("shift_end")]
        public TimeSpan ShiftEnd { get; set; }

        [Column("branch")]
        [MaxLength(100)]
        public string Branch { get; set; } = "Main Branch";

        [Column("role")]
        [MaxLength(50)]
        public string? Role { get; set; }

        [Column("notes")]
        public string? Notes { get; set; }

        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; } = "scheduled"; // scheduled, completed, cancelled

        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; } = null!;
    }
}
