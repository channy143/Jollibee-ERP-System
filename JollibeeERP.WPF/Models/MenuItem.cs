using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JollibeeERP.Models
{
    [Table("menu_items")]
    public class MenuItem
    {
        [Key]
        [Column("menu_item_id")]
        public int MenuItemId { get; set; }

        [Required]
        [Column("item_code")]
        [MaxLength(20)]
        public string ItemCode { get; set; } = string.Empty;

        [Required]
        [Column("name")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column("category")]
        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [Column("price")]
        public decimal Price { get; set; }

        [Column("recipe_id")]
        public int? RecipeId { get; set; }

        [Column("available")]
        public bool Available { get; set; } = true;

        [Column("image_bytes")]
        public byte[]? ImageData { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [ForeignKey("RecipeId")]
        public virtual Recipe? Recipe { get; set; }
    }
}
