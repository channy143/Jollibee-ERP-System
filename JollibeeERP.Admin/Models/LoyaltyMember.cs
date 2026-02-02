using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JollibeeERP.Models
{
    [Table("loyalty_members")]
    public class LoyaltyMember
    {
        [Key]
        [Column("member_id")]
        public int MemberId { get; set; }

        [Required]
        [Column("member_code")]
        [MaxLength(20)]
        public string MemberCode { get; set; } = string.Empty;

        [Required]
        [Column("full_name")]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Column("email")]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Required]
        [Column("phone")]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Column("points")]
        public int Points { get; set; } = 0;

        [Column("lifetime_points")]
        public int LifetimePoints { get; set; } = 0;

        [Column("tier")]
        [MaxLength(20)]
        public string Tier { get; set; } = "bronze"; // bronze, silver, gold, platinum

        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; } = "active"; // active, inactive

        [Column("join_date")]
        public DateTime JoinDate { get; set; }

        [Required]
        [Column("joined_date")]
        public DateTime JoinedDate { get; set; }
    }
}
