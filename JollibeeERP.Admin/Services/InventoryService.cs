using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using JollibeeERP.Models;

namespace JollibeeERP.Services
{
    public class InventoryService
    {
        private readonly DatabaseContext _context;

        public InventoryService(DatabaseContext context)
        {
            _context = context;
        }

        // INGREDIENTS
        public async Task<List<Ingredient>> GetAllIngredientsAsync()
        {
            return await _context.Ingredients.OrderBy(i => i.Name).ToListAsync();
        }

        public async Task<List<Ingredient>> GetLowStockIngredientsAsync()
        {
            return await _context.Ingredients
                .Where(i => i.StockQuantity <= i.ReorderPoint)
                .OrderBy(i => i.StockQuantity)
                .ToListAsync();
        }

        public async Task<(bool Success, string Message)> AddIngredientAsync(Ingredient ingredient)
        {
            try
            {
                var exists = await _context.Ingredients.AnyAsync(i => i.IngredientCode == ingredient.IngredientCode);
                if (exists)
                    return (false, "Ingredient code already exists.");

                ingredient.CreatedAt = DateTime.Now;
                ingredient.UpdatedAt = DateTime.Now;
                UpdateIngredientStatus(ingredient);

                _context.Ingredients.Add(ingredient);
                await _context.SaveChangesAsync();

                return (true, "Ingredient added successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateIngredientAsync(Ingredient ingredient)
        {
            try
            {
                ingredient.UpdatedAt = DateTime.Now;
                UpdateIngredientStatus(ingredient);

                _context.Ingredients.Update(ingredient);
                await _context.SaveChangesAsync();

                return (true, "Ingredient updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<bool> DeleteIngredientAsync(int ingredientId)
        {
            try
            {
                var ingredient = await _context.Ingredients.FindAsync(ingredientId);
                if (ingredient == null) return false;

                _context.Ingredients.Remove(ingredient);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void UpdateIngredientStatus(Ingredient ingredient)
        {
            if (ingredient.StockQuantity <= 0)
                ingredient.Status = "out_of_stock";
            else if (ingredient.StockQuantity <= ingredient.ReorderPoint)
                ingredient.Status = "low_stock";
            else
                ingredient.Status = "in_stock";
        }

        // RECIPES
        public async Task<List<Recipe>> GetAllRecipesAsync()
        {
            return await _context.Recipes
                .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
                .OrderBy(r => r.Name)
                .ToListAsync();
        }

        public async Task<Recipe?> GetRecipeByIdAsync(int recipeId)
        {
            return await _context.Recipes
                .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(r => r.RecipeId == recipeId);
        }

        public async Task<(bool Success, string Message)> AddRecipeAsync(Recipe recipe, List<(int IngredientId, decimal Quantity)> ingredients)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var exists = await _context.Recipes.AnyAsync(r => r.RecipeCode == recipe.RecipeCode);
                if (exists)
                    return (false, "Recipe code already exists.");

                _context.Recipes.Add(recipe);
                await _context.SaveChangesAsync();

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

                return (true, "Recipe added successfully.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<bool> CheckIngredientAvailabilityAsync(int recipeId, int quantity)
        {
            var recipe = await GetRecipeByIdAsync(recipeId);
            if (recipe == null) return false;

            foreach (var ri in recipe.RecipeIngredients)
            {
                var requiredQuantity = ri.QuantityNeeded * quantity;
                if (ri.Ingredient.StockQuantity < requiredQuantity)
                    return false;
            }

            return true;
        }

        public async Task DeductIngredientsForRecipeAsync(int recipeId, int quantity, int orderId, int? userId)
        {
            var recipe = await GetRecipeByIdAsync(recipeId);
            if (recipe == null) return;

            foreach (var ri in recipe.RecipeIngredients)
            {
                var ingredient = await _context.Ingredients.FindAsync(ri.IngredientId);
                if (ingredient == null) continue;

                var deductQuantity = ri.QuantityNeeded * quantity;
                ingredient.StockQuantity -= deductQuantity;
                ingredient.UpdatedAt = DateTime.Now;
                UpdateIngredientStatus(ingredient);

                // Log transaction
                var transaction = new InventoryTransaction
                {
                    IngredientId = ingredient.IngredientId,
                    TransactionType = "usage",
                    Quantity = -deductQuantity,
                    ReferenceType = "order",
                    ReferenceId = orderId,
                    Notes = $"Used for order #{orderId}",
                    CreatedBy = userId,
                    CreatedAt = DateTime.Now
                };

                _context.InventoryTransactions.Add(transaction);
            }

            await _context.SaveChangesAsync();
        }

        // MENU ITEMS
        public async Task<List<MenuItem>> GetAllMenuItemsAsync()
        {
            return await _context.MenuItems
                .Include(m => m.Recipe)
                .OrderBy(m => m.Category)
                .ThenBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<List<MenuItem>> GetMenuItemsByCategoryAsync(string category)
        {
            return await _context.MenuItems
                .Where(m => m.Category == category && m.Available)
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<(bool Success, string Message)> AddMenuItemAsync(MenuItem menuItem)
        {
            try
            {
                var exists = await _context.MenuItems.AnyAsync(m => m.ItemCode == menuItem.ItemCode);
                if (exists)
                    return (false, "Item code already exists.");

                _context.MenuItems.Add(menuItem);
                await _context.SaveChangesAsync();

                var initialLen = menuItem.ImageData?.Length ?? 0;

                // Write image bytes directly using a DbCommand with a binary parameter
                var connection = _context.Database.GetDbConnection();
                if (connection.State != ConnectionState.Open)
                {
                    await connection.OpenAsync();
                }

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "UPDATE menu_items SET image_bytes = @image WHERE menu_item_id = @id";

                    var imageParam = command.CreateParameter();
                    imageParam.ParameterName = "@image";
                    imageParam.DbType = DbType.Binary;
                    imageParam.Value = (object)(menuItem.ImageData ?? Array.Empty<byte>());
                    command.Parameters.Add(imageParam);

                    var idParam = command.CreateParameter();
                    idParam.ParameterName = "@id";
                    idParam.DbType = DbType.Int32;
                    idParam.Value = menuItem.MenuItemId;
                    command.Parameters.Add(idParam);

                    var affected = await command.ExecuteNonQueryAsync();

                    // Reload entity from DB to confirm what was actually stored
                    await _context.Entry(menuItem).ReloadAsync();
                    var dbLen = menuItem.ImageData?.Length ?? 0;

                    MessageBox.Show($"DEBUG Admin Add: id={menuItem.MenuItemId}, initialLen={initialLen}, rows={affected}, dbLen={dbLen}",
                        "Debug", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                return (true, "Menu item added successfully.");
            }
            catch (Exception ex)
            {
                var root = ex;
                while (root.InnerException != null)
                {
                    root = root.InnerException;
                }

                return (false, $"Error: {root.Message}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateMenuItemAsync(MenuItem menuItem)
        {
            try
            {
                _context.MenuItems.Update(menuItem);
                await _context.SaveChangesAsync();

                var initialLen = menuItem.ImageData?.Length ?? 0;

                // Write image bytes directly using a DbCommand with a binary parameter
                var connection = _context.Database.GetDbConnection();
                if (connection.State != ConnectionState.Open)
                {
                    await connection.OpenAsync();
                }

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "UPDATE menu_items SET image_bytes = @image WHERE menu_item_id = @id";

                    var imageParam = command.CreateParameter();
                    imageParam.ParameterName = "@image";
                    imageParam.DbType = DbType.Binary;
                    imageParam.Value = (object)(menuItem.ImageData ?? Array.Empty<byte>());
                    command.Parameters.Add(imageParam);

                    var idParam = command.CreateParameter();
                    idParam.ParameterName = "@id";
                    idParam.DbType = DbType.Int32;
                    idParam.Value = menuItem.MenuItemId;
                    command.Parameters.Add(idParam);

                    var affected = await command.ExecuteNonQueryAsync();

                    // Reload entity from DB to confirm what was actually stored
                    await _context.Entry(menuItem).ReloadAsync();
                    var dbLen = menuItem.ImageData?.Length ?? 0;

                    MessageBox.Show($"DEBUG Admin Update: id={menuItem.MenuItemId}, initialLen={initialLen}, rows={affected}, dbLen={dbLen}",
                        "Debug", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                return (true, "Menu item updated successfully.");
            }
            catch (Exception ex)
            {
                var root = ex;
                while (root.InnerException != null)
                {
                    root = root.InnerException;
                }

                return (false, $"Error: {root.Message}");
            }
        }

        public async Task<bool> DeleteMenuItemAsync(int menuItemId)
        {
            try
            {
                var menuItem = await _context.MenuItems.FindAsync(menuItemId);
                if (menuItem == null) return false;

                _context.MenuItems.Remove(menuItem);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<decimal> CalculateTotalInventoryValueAsync()
        {
            var ingredients = await _context.Ingredients.ToListAsync();
            return ingredients.Sum(i => i.TotalValue);
        }

        // INVENTORY TRANSACTIONS
        public async Task<(bool Success, string Message)> RecordTransactionAsync(
            int ingredientId,
            string transactionType,
            decimal quantity,
            string? notes = null,
            int? userId = null)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var ingredient = await _context.Ingredients.FindAsync(ingredientId);
                if (ingredient == null)
                    return (false, "Ingredient not found.");

                // Update stock quantity
                if (transactionType == "purchase" || transactionType == "adjustment")
                    ingredient.StockQuantity += quantity;
                else if (transactionType == "usage" || transactionType == "waste")
                    ingredient.StockQuantity -= quantity;

                ingredient.UpdatedAt = DateTime.Now;
                UpdateIngredientStatus(ingredient);

                // Log transaction
                var invTransaction = new InventoryTransaction
                {
                    IngredientId = ingredientId,
                    TransactionType = transactionType,
                    Quantity = quantity,
                    Notes = notes,
                    CreatedBy = userId,
                    CreatedAt = DateTime.Now
                };

                _context.InventoryTransactions.Add(invTransaction);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, "Transaction recorded successfully.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<List<InventoryTransaction>> GetTransactionsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.InventoryTransactions
                .Include(t => t.Ingredient)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(t => t.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.CreatedAt <= endDate.Value);

            return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        }
        
        public async Task<List<IngredientUsageSummary>> GetIngredientUsageForDateAsync(DateTime date)
        {
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);

            using (var context = new DatabaseContext())
            {
                var usageTransactions = await context.InventoryTransactions
                    .Include(t => t.Ingredient)
                    .Where(t => t.TransactionType == "usage" &&
                                t.CreatedAt >= startDate &&
                                t.CreatedAt < endDate)
                    .AsNoTracking()
                    .ToListAsync();

                var result = usageTransactions
                    .GroupBy(t => t.IngredientId)
                    .Select(g =>
                    {
                        var ingredient = g.First().Ingredient;
                        var used = g.Sum(t => Math.Abs(t.Quantity));

                        return new IngredientUsageSummary
                        {
                            IngredientId = ingredient.IngredientId,
                            IngredientName = ingredient.Name,
                            Unit = ingredient.Unit,
                            QuantityUsed = used,
                            // Current stock is the ingredient's latest stock value,
                            // which already reflects all deductions including today's usage.
                            CurrentStock = ingredient.StockQuantity
                        };
                    })
                    .OrderByDescending(x => x.QuantityUsed)
                    .ToList();

                return result;
            }
        }
    }

    public class IngredientUsageSummary
    {
        public int IngredientId { get; set; }
        public string IngredientName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal QuantityUsed { get; set; }
        public decimal CurrentStock { get; set; }
    }
}
