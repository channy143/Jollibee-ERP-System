using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JollibeeERP.Models;

namespace JollibeeERP.Services
{
    public class RecipeService
    {
        private readonly DatabaseContext _context;

        public RecipeService(DatabaseContext context)
        {
            _context = context;
        }

        // Get all recipes
        public async Task<List<Recipe>> GetRecipesAsync()
        {
            return await _context.Recipes
                .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
                .AsNoTracking()
                .ToListAsync();
        }

        // Get recipe by ID
        public async Task<Recipe?> GetRecipeByIdAsync(int recipeId)
        {
            return await _context.Recipes
                .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RecipeId == recipeId);
        }

        // Create new recipe
        public async Task<Recipe> CreateRecipeAsync(Recipe recipe, List<(int IngredientId, decimal Quantity)> ingredients)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Add recipe
                    _context.Recipes.Add(recipe);
                    await _context.SaveChangesAsync();

                    // Add recipe ingredients
                    foreach (var (ingredientId, quantity) in ingredients)
                    {
                        var recipeIngredient = new RecipeIngredient
                        {
                            RecipeId = recipe.RecipeId,
                            IngredientId = ingredientId,
                            QuantityNeeded = quantity
                        };
                        _context.RecipeIngredients.Add(recipeIngredient);
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return recipe;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }

        // Update recipe
        public async Task<Recipe> UpdateRecipeAsync(Recipe recipe, List<(int IngredientId, decimal Quantity)> ingredients)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Always work with the entity instance that is tracked by this DbContext
                    var existingRecipe = await _context.Recipes
                        .Include(r => r.RecipeIngredients)
                        .FirstOrDefaultAsync(r => r.RecipeId == recipe.RecipeId);

                    if (existingRecipe == null)
                    {
                        throw new InvalidOperationException("Recipe not found.");
                    }

                    // Update scalar properties
                    existingRecipe.RecipeCode = recipe.RecipeCode;
                    existingRecipe.Name = recipe.Name;
                    existingRecipe.Description = recipe.Description;
                    existingRecipe.PreparationTime = recipe.PreparationTime;

                    // Remove old recipe ingredients
                    _context.RecipeIngredients.RemoveRange(existingRecipe.RecipeIngredients);

                    // Add new recipe ingredients
                    foreach (var (ingredientId, quantity) in ingredients)
                    {
                        var recipeIngredient = new RecipeIngredient
                        {
                            RecipeId = existingRecipe.RecipeId,
                            IngredientId = ingredientId,
                            QuantityNeeded = quantity
                        };
                        _context.RecipeIngredients.Add(recipeIngredient);
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return existingRecipe;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }

        // Delete recipe
        public async Task<bool> DeleteRecipeAsync(int recipeId)
        {
            var recipe = await _context.Recipes.FindAsync(recipeId);
            if (recipe == null)
                return false;

            _context.Recipes.Remove(recipe);
            await _context.SaveChangesAsync();
            return true;
        }

        // Check if recipe can be made (enough ingredients)
        public async Task<bool> CanMakeRecipeAsync(int recipeId)
        {
            var recipeIngredients = await _context.RecipeIngredients
                .Include(ri => ri.Ingredient)
                .Where(ri => ri.RecipeId == recipeId)
                .AsNoTracking()
                .ToListAsync();

            foreach (var ri in recipeIngredients)
            {
                if (ri.Ingredient.StockQuantity < ri.QuantityNeeded)
                    return false;
            }

            return true;
        }

        // Deduct ingredients when recipe is used
        public async Task<bool> UseRecipeIngredientsAsync(int recipeId, int quantity = 1)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var recipeIngredients = await _context.RecipeIngredients
                        .Include(ri => ri.Ingredient)
                        .Where(ri => ri.RecipeId == recipeId)
                        .ToListAsync();

                    foreach (var ri in recipeIngredients)
                    {
                        var totalNeeded = ri.QuantityNeeded * quantity;
                        if (ri.Ingredient.StockQuantity < totalNeeded)
                        {
                            await transaction.RollbackAsync();
                            return false;
                        }

                        ri.Ingredient.StockQuantity -= totalNeeded;
                        _context.Ingredients.Update(ri.Ingredient);
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return true;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }

        // Get recipe cost (sum of ingredient costs)
        public async Task<decimal> GetRecipeCostAsync(int recipeId)
        {
            var recipeIngredients = await _context.RecipeIngredients
                .Include(ri => ri.Ingredient)
                .Where(ri => ri.RecipeId == recipeId)
                .AsNoTracking()
                .ToListAsync();

            return recipeIngredients.Sum(ri => ri.QuantityNeeded * ri.Ingredient.CostPerUnit);
        }
    }
}
