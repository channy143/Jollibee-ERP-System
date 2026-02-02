using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Windows.Media;

namespace JollibeeERP.Models
{
    [Table("orders")]
    public class Order
    {
        [Key]
        [Column("order_id")]
        public int OrderId { get; set; }

        [Required]
        [Column("order_number")]
        [MaxLength(20)]
        public string OrderNumber { get; set; } = string.Empty;

        [Column("customer_name")]
        [MaxLength(100)]
        public string CustomerName { get; set; } = "Walk-in";

        [Required]
        [Column("order_type")]
        [MaxLength(20)]
        public string OrderType { get; set; } = string.Empty; // dine_in, takeout, delivery

        [Required]
        [Column("subtotal")]
        public decimal Subtotal { get; set; }

        [Required]
        [Column("tax")]
        public decimal Tax { get; set; }

        [Required]
        [Column("total")]
        public decimal Total { get; set; }

        [Required]
        [Column("payment_method")]
        [MaxLength(20)]
        public string PaymentMethod { get; set; } = string.Empty; // cash, card, gcash, ewallet

        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; } = "pending"; // pending, in_progress, completed, cancelled

        [Column("created_by")]
        public int? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("CreatedBy")]
        public virtual User? Creator { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // Computed properties for UI binding
        [NotMapped]
        public DateTime OrderDate => CreatedAt;

        [NotMapped]
        public int ItemCount => OrderItems?.Sum(oi => oi.Quantity) ?? 0;

        [NotMapped]
        public SolidColorBrush StatusColor
        {
            get
            {
                return Status?.ToLower() switch
                {
                    "pending" => new SolidColorBrush(Color.FromRgb(234, 179, 8)), // Yellow
                    "preparing" => new SolidColorBrush(Color.FromRgb(251, 146, 60)), // Orange
                    "ready" => new SolidColorBrush(Color.FromRgb(59, 130, 246)), // Blue
                    "completed" => new SolidColorBrush(Color.FromRgb(34, 197, 94)), // Green
                    "cancelled" => new SolidColorBrush(Color.FromRgb(239, 68, 68)), // Red
                    _ => new SolidColorBrush(Colors.Gray)
                };
            }
        }
    }

    [Table("order_items")]
    public class OrderItem
    {
        [Key]
        [Column("order_item_id")]
        public int OrderItemId { get; set; }

        [Required]
        [Column("order_id")]
        public int OrderId { get; set; }

        [Required]
        [Column("menu_item_id")]
        public int MenuItemId { get; set; }

        [Required]
        [Column("quantity")]
        public int Quantity { get; set; }

        [Required]
        [Column("unit_price")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Column("subtotal")]
        public decimal Subtotal { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; } = null!;

        [ForeignKey("MenuItemId")]
        public virtual MenuItem MenuItem { get; set; } = null!;
    }
}
