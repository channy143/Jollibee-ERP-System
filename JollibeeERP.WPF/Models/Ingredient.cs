using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;

namespace JollibeeERP.Models
{
    [Table("ingredients")]
    public class Ingredient
    {
        [Key]
        [Column("ingredient_id")]
        public int IngredientId { get; set; }

        [Required]
        [Column("ingredient_code")]
        [MaxLength(20)]
        public string IngredientCode { get; set; } = string.Empty;

        [Required]
        [Column("name")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column("unit")]
        [MaxLength(20)]
        public string Unit { get; set; } = string.Empty;

        [Required]
        [Column("stock_quantity")]
        public decimal StockQuantity { get; set; }

        [Required]
        [Column("cost_per_unit")]
        public decimal CostPerUnit { get; set; }

        [Required]
        [Column("reorder_point")]
        public decimal ReorderPoint { get; set; }

        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; } = "in_stock"; // in_stock, low_stock, out_of_stock

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        public decimal TotalValue => StockQuantity * CostPerUnit;

        [NotMapped]
        public bool IsLowStock => StockQuantity <= ReorderPoint;

        // UI compatibility properties
        [NotMapped]
        public string ItemCode => IngredientCode;

        [NotMapped]
        public string ItemName => Name;

        [NotMapped]
        public decimal Quantity => StockQuantity;

        [NotMapped]
        public decimal ReorderLevel => ReorderPoint;

        [NotMapped]
        public decimal UnitCost
        {
            get => CostPerUnit;
            set => CostPerUnit = value;
        }

        [NotMapped]
        public string? Category { get; set; }

        [NotMapped]
        public SolidColorBrush StatusColor
        {
            get
            {
                return Status?.ToLower() switch
                {
                    "in_stock" => new SolidColorBrush(Color.FromRgb(34, 197, 94)), // Green
                    "low_stock" => new SolidColorBrush(Color.FromRgb(251, 146, 60)), // Orange
                    "out_of_stock" => new SolidColorBrush(Color.FromRgb(239, 68, 68)), // Red
                    _ => new SolidColorBrush(Colors.Gray)
                };
            }
        }
    }
}
