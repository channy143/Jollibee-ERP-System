using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JollibeeERP.Models
{
    [Table("payroll")]
    public class Payroll
    {
        [Key]
        [Column("payroll_id")]
        public int PayrollId { get; set; }

        [Required]
        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [Required]
        [Column("period_start")]
        public DateTime PeriodStart { get; set; }

        [Required]
        [Column("period_end")]
        public DateTime PeriodEnd { get; set; }

        [Required]
        [Column("basic_salary")]
        public decimal BasicSalary { get; set; }

        [Column("benefits")]
        public decimal Benefits { get; set; }

        [Column("deductions")]
        public decimal Deductions { get; set; }

        [Required]
        [Column("net_pay")]
        public decimal NetPay { get; set; }

        [Column("payment_date")]
        public DateTime? PaymentDate { get; set; }

        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; } = "pending"; // pending, processed, paid

        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; } = null!;

        // UI compatibility properties
        [NotMapped]
        public string Period => $"{PeriodStart:MMM dd} - {PeriodEnd:MMM dd, yyyy}";

        [NotMapped]
        public int EmployeeCount => 1; // Single employee per payroll record

        [NotMapped]
        public decimal TotalAmount => NetPay;

        [NotMapped]
        public DateTime ProcessedDate => PaymentDate ?? DateTime.Now;

        [NotMapped]
        public string ProcessedBy => "System";
    }
}
