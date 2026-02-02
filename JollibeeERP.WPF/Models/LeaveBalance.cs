using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JollibeeERP.Models
{
    [Table("leave_balances")]
    public class LeaveBalance
    {
        [Key]
        [Column("balance_id")]
        public int BalanceId { get; set; }

        [Required]
        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [Required]
        [Column("year")]
        public int Year { get; set; }

        [Column("sick_leave_total")]
        public int SickLeaveTotal { get; set; } = 15;

        [Column("sick_leave_used")]
        public decimal SickLeaveUsed { get; set; } = 0;

        [Column("vacation_leave_total")]
        public int VacationLeaveTotal { get; set; } = 15;

        [Column("vacation_leave_used")]
        public decimal VacationLeaveUsed { get; set; } = 0;

        [Column("emergency_leave_total")]
        public int EmergencyLeaveTotal { get; set; } = 5;

        [Column("emergency_leave_used")]
        public decimal EmergencyLeaveUsed { get; set; } = 0;

        [Column("personal_leave_total")]
        public int PersonalLeaveTotal { get; set; } = 5;

        [Column("personal_leave_used")]
        public decimal PersonalLeaveUsed { get; set; } = 0;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; } = null!;

        // Computed properties
        [NotMapped]
        public decimal SickLeaveRemaining => SickLeaveTotal - SickLeaveUsed;

        [NotMapped]
        public decimal VacationLeaveRemaining => VacationLeaveTotal - VacationLeaveUsed;

        [NotMapped]
        public decimal EmergencyLeaveRemaining => EmergencyLeaveTotal - EmergencyLeaveUsed;

        [NotMapped]
        public decimal PersonalLeaveRemaining => PersonalLeaveTotal - PersonalLeaveUsed;

        [NotMapped]
        public decimal TotalLeaveRemaining => 
            SickLeaveRemaining + VacationLeaveRemaining + 
            EmergencyLeaveRemaining + PersonalLeaveRemaining;

        public decimal GetRemainingByType(string leaveType)
        {
            return leaveType?.ToLower() switch
            {
                "sick" => SickLeaveRemaining,
                "vacation" => VacationLeaveRemaining,
                "emergency" => EmergencyLeaveRemaining,
                "personal" => PersonalLeaveRemaining,
                _ => 0
            };
        }

        public bool HasSufficientBalance(string leaveType, decimal daysRequested)
        {
            var remaining = GetRemainingByType(leaveType);
            return remaining >= daysRequested;
        }
    }
}
