using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JollibeeERP.Models
{
    [Table("inventory_transactions")]
    public class InventoryTransaction
    {
        [Key]
        [Column("transaction_id")]
        public int TransactionId { get; set; }

        [Required]
        [Column("ingredient_id")]
        public int IngredientId { get; set; }

        [Required]
        [Column("transaction_type")]
        [MaxLength(20)]
        public string TransactionType { get; set; } = string.Empty; // purchase, usage, adjustment, waste

        [Required]
        [Column("quantity")]
        public decimal Quantity { get; set; }

        [Column("reference_type")]
        [MaxLength(50)]
        public string? ReferenceType { get; set; }

        [Column("reference_id")]
        public int? ReferenceId { get; set; }

        [Column("notes")]
        public string? Notes { get; set; }

        [Column("created_by")]
        public int? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("IngredientId")]
        public virtual Ingredient Ingredient { get; set; } = null!;

        [ForeignKey("CreatedBy")]
        public virtual User? Creator { get; set; }
    }
}
