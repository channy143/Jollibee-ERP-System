using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;

namespace JollibeeERP.Models
{
    [Table("leave_requests")]
    public class LeaveRequest
    {
        [Key]
        [Column("leave_request_id")]
        public int LeaveRequestId { get; set; }

        [Required]
        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [Required]
        [Column("leave_type")]
        [MaxLength(50)]
        public string LeaveType { get; set; } = string.Empty; // sick, vacation, emergency, personal

        [Required]
        [Column("start_date")]
        public DateTime StartDate { get; set; }

        [Required]
        [Column("end_date")]
        public DateTime EndDate { get; set; }

        [Required]
        [Column("days_count")]
        public decimal DaysCount { get; set; }

        [Required]
        [Column("reason")]
        public string Reason { get; set; } = string.Empty;

        [Column("attachment_path")]
        [MaxLength(255)]
        public string? AttachmentPath { get; set; }

        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; } = "pending"; // pending, approved, rejected

        [Column("reviewed_by")]
        public int? ReviewedBy { get; set; }

        [Column("review_notes")]
        public string? ReviewNotes { get; set; }

        [Column("reviewed_at")]
        public DateTime? ReviewedAt { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; } = null!;

        [ForeignKey("ReviewedBy")]
        public virtual User? Reviewer { get; set; }

        // Computed properties for UI
        [NotMapped]
        public string EmployeeName => Employee?.FullName ?? "";

        [NotMapped]
        public string LeaveTypeDisplay => LeaveType switch
        {
            "sick" => "Sick Leave",
            "vacation" => "Vacation Leave",
            "emergency" => "Emergency Leave",
            "personal" => "Personal Leave",
            _ => LeaveType
        };

        [NotMapped]
        public string DateRange => $"{StartDate:MMM dd} - {EndDate:MMM dd, yyyy}";

        [NotMapped]
        public string StatusDisplay => Status switch
        {
            "pending" => "⏳ Pending",
            "approved" => "✅ Approved",
            "rejected" => "❌ Rejected",
            _ => Status
        };

        [NotMapped]
        public SolidColorBrush StatusColor
        {
            get
            {
                return Status?.ToLower() switch
                {
                    "pending" => new SolidColorBrush(Color.FromRgb(251, 146, 60)), // Orange
                    "approved" => new SolidColorBrush(Color.FromRgb(34, 197, 94)), // Green
                    "rejected" => new SolidColorBrush(Color.FromRgb(239, 68, 68)), // Red
                    _ => new SolidColorBrush(Colors.Gray)
                };
            }
        }

        [NotMapped]
        public int DaysUntilStart => (StartDate.Date - DateTime.Today).Days;

        [NotMapped]
        public bool IsUpcoming => StartDate > DateTime.Today;

        [NotMapped]
        public bool IsActive => DateTime.Today >= StartDate && DateTime.Today <= EndDate && Status == "approved";
    }
}
