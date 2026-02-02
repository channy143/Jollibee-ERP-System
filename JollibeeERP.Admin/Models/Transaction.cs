using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JollibeeERP.Models
{
    [Table("transactions")]
    public class Transaction
    {
        [Key]
        [Column("transaction_id")]
        public int TransactionId { get; set; }

        [Required]
        [Column("transaction_number")]
        [MaxLength(50)]
        public string TransactionNumber { get; set; } = string.Empty;

        [Required]
        [Column("order_id")]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public Order? Order { get; set; }

        [Column("kiosk_id")]
        public int? KioskId { get; set; }

        [ForeignKey("KioskId")]
        public KioskTerminal? Kiosk { get; set; }

        [Required]
        [Column("terminal")]
        [MaxLength(50)]
        public string Terminal { get; set; } = string.Empty;

        [Required]
        [Column("cashier")]
        [MaxLength(100)]
        public string Cashier { get; set; } = string.Empty;

        [Required]
        [Column("payment_method")]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } = string.Empty;

        [Required]
        [Column("amount")]
        public decimal Amount { get; set; }

        [Column("amount_tendered")]
        public decimal? AmountTendered { get; set; }

        [Column("change_amount")]
        public decimal? ChangeAmount { get; set; }

        [Column("reference_number")]
        [MaxLength(100)]
        public string? ReferenceNumber { get; set; }

        [Required]
        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; } = "completed"; // completed, cancelled, refunded

        [Column("transaction_date")]
        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // UI compatibility properties
        [NotMapped]
        public DateTime DateTime => TransactionDate;

        [NotMapped]
        public KioskTerminal? KioskTerminal => Kiosk;

        [NotMapped]
        public int Items => Order?.OrderItems?.Count ?? 0;

        [NotMapped]
        public decimal TotalAmount => Amount;
    }
}
