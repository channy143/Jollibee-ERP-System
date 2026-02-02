using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;

namespace JollibeeERP.Models
{
    [Table("employees")]
    public class Employee
    {
        [Key]
        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [Column("user_id")]
        public int? UserId { get; set; }

        [Required]
        [Column("employee_code")]
        [MaxLength(20)]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required]
        [Column("first_name")]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Column("last_name")]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [Column("position")]
        [MaxLength(50)]
        public string Position { get; set; } = string.Empty;

        [Required]
        [Column("department")]
        [MaxLength(50)]
        public string Department { get; set; } = string.Empty;

        [Column("email")]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Column("phone")]
        [MaxLength(20)]
        public string? Phone { get; set; }

        [Required]
        [Column("salary")]
        public decimal Salary { get; set; }

        [Required]
        [Column("hire_date")]
        public DateTime HireDate { get; set; }

        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; } = "active";

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        // UI compatibility properties
        [NotMapped]
        public string Contact => Phone ?? "";

        [NotMapped]
        public SolidColorBrush StatusColor
        {
            get
            {
                return Status?.ToLower() switch
                {
                    "active" => new SolidColorBrush(Color.FromRgb(34, 197, 94)), // Green
                    "on_leave" => new SolidColorBrush(Color.FromRgb(251, 146, 60)), // Orange
                    "inactive" => new SolidColorBrush(Color.FromRgb(239, 68, 68)), // Red
                    _ => new SolidColorBrush(Colors.Gray)
                };
            }
        }
    }
}
