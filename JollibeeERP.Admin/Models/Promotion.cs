using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JollibeeERP.Models
{
    [Table("promotions")]
    public class Promotion
    {
        [Key]
        [Column("promotion_id")]
        public int PromotionId { get; set; }

        [Required]
        [Column("promotion_code")]
        [MaxLength(50)]
        public string PromotionCode { get; set; } = string.Empty;

        [Required]
        [Column("name")]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Column("description")]
        public string? Description { get; set; }

        [Required]
        [Column("discount_type")]
        [MaxLength(20)]
        public string DiscountType { get; set; } = "percentage"; // percentage, fixed_amount

        [Required]
        [Column("discount_value")]
        public decimal DiscountValue { get; set; }

        [Column("min_purchase")]
        public decimal? MinPurchase { get; set; }

        [Column("max_discount")]
        public decimal? MaxDiscount { get; set; }

        [Required]
        [Column("start_date")]
        public DateTime StartDate { get; set; }

        [Required]
        [Column("end_date")]
        public DateTime EndDate { get; set; }

        [Required]
        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; } = "active"; // active, inactive, expired

        [Column("usage_limit")]
        public int? UsageLimit { get; set; }

        [Column("usage_count")]
        public int UsageCount { get; set; } = 0;

        [Column("created_by")]
        public int? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
