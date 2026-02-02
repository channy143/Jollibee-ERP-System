using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JollibeeERP.Models
{
    [Table("recipes")]
    public class Recipe
    {
        [Key]
        [Column("recipe_id")]
        public int RecipeId { get; set; }

        [Required]
        [Column("recipe_code")]
        [MaxLength(20)]
        public string RecipeCode { get; set; } = string.Empty;

        [Required]
        [Column("name")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Column("description")]
        public string? Description { get; set; }

        [Column("preparation_time")]
        public int? PreparationTime { get; set; }

        public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
    }

    [Table("recipe_ingredients")]
    public class RecipeIngredient
    {
        [Key]
        [Column("recipe_ingredient_id")]
        public int RecipeIngredientId { get; set; }

        [Required]
        [Column("recipe_id")]
        public int RecipeId { get; set; }

        [Required]
        [Column("ingredient_id")]
        public int IngredientId { get; set; }

        [Required]
        [Column("quantity_needed")]
        public decimal QuantityNeeded { get; set; }

        [ForeignKey("RecipeId")]
        public virtual Recipe Recipe { get; set; } = null!;

        [ForeignKey("IngredientId")]
        public virtual Ingredient Ingredient { get; set; } = null!;
    }
}
