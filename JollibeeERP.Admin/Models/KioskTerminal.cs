using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;

namespace JollibeeERP.Models
{
    [Table("kiosk_terminals")]
    public class KioskTerminal
    {
        [Key]
        [Column("kiosk_id")]
        public int KioskId { get; set; }

        [Required]
        [Column("kiosk_code")]
        [MaxLength(50)]
        public string KioskCode { get; set; } = string.Empty;

        [Required]
        [Column("location")]
        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; } = "offline"; // online, offline, maintenance

        [Column("ip_address")]
        [MaxLength(50)]
        public string? IpAddress { get; set; }

        [Column("last_heartbeat")]
        public DateTime? LastHeartbeat { get; set; }

        [Column("total_orders_today")]
        public int TotalOrdersToday { get; set; } = 0;

        [Column("total_revenue_today")]
        public decimal TotalRevenueToday { get; set; } = 0;

        [Column("uptime_percentage")]
        public decimal UptimePercentage { get; set; } = 100;

        [Column("avg_order_time")]
        public decimal AvgOrderTime { get; set; } = 0; // in minutes

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // UI compatibility properties
        [NotMapped]
        public string TerminalName => KioskCode;

        [NotMapped]
        public int OrdersToday => TotalOrdersToday;

        [NotMapped]
        public SolidColorBrush StatusColor
        {
            get
            {
                return Status?.ToLower() switch
                {
                    "online" => new SolidColorBrush(Color.FromRgb(34, 197, 94)), // Green
                    "offline" => new SolidColorBrush(Color.FromRgb(239, 68, 68)), // Red
                    "maintenance" => new SolidColorBrush(Color.FromRgb(251, 146, 60)), // Orange
                    _ => new SolidColorBrush(Colors.Gray)
                };
            }
        }
    }
}
