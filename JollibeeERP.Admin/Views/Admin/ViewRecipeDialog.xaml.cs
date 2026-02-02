using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class ViewRecipeDialog : Window
    {
        private readonly RecipeService _recipeService;
        private readonly Recipe _recipe;

        public ViewRecipeDialog(Recipe recipe)
        {
            InitializeComponent();
            _recipeService = ServiceProvider.GetRecipeService();
            _recipe = recipe;
            
            Loaded += ViewRecipeDialog_Loaded;
        }

        private async void ViewRecipeDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadRecipeDetailsAsync();
        }

        private async Task LoadRecipeDetailsAsync()
        {
            try
            {
                // Load full recipe details with ingredients
                var recipe = await _recipeService.GetRecipeByIdAsync(_recipe.RecipeId);
                
                if (recipe == null)
                {
                    MessageBox.Show("Recipe not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                // Set header information
                RecipeNameTextBlock.Text = recipe.Name;
                RecipeCodeTextBlock.Text = $"Code: {recipe.RecipeCode}";

                // Set recipe information
                PrepTimeTextBlock.Text = recipe.PreparationTime?.ToString() ?? "0";
                IngredientCountTextBlock.Text = recipe.RecipeIngredients.Count.ToString();
                DescriptionTextBlock.Text = string.IsNullOrWhiteSpace(recipe.Description) 
                    ? "No description provided" 
                    : recipe.Description;

                // Calculate total cost
                var totalCost = await _recipeService.GetRecipeCostAsync(recipe.RecipeId);
                TotalCostTextBlock.Text = $"₱{totalCost:N2}";

                // Check if recipe can be made
                var canMake = await _recipeService.CanMakeRecipeAsync(recipe.RecipeId);
                UpdateAvailabilityStatus(canMake);

                // Prepare ingredient display data
                var ingredientDisplayItems = recipe.RecipeIngredients.Select(ri => new RecipeIngredientDisplayItem
                {
                    Ingredient = ri.Ingredient,
                    QuantityNeeded = ri.QuantityNeeded,
                    TotalCost = ri.QuantityNeeded * ri.Ingredient.CostPerUnit,
                    IsAvailable = ri.Ingredient.StockQuantity >= ri.QuantityNeeded
                }).ToList();

                IngredientsDataGrid.ItemsSource = ingredientDisplayItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading recipe details: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateAvailabilityStatus(bool canMake)
        {
            if (canMake)
            {
                AvailabilityBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#28A745"));
                AvailabilityTextBlock.Text = "✓ Can Make";
            }
            else
            {
                AvailabilityBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC3545"));
                AvailabilityTextBlock.Text = "✗ Insufficient Stock";
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    // Helper class for displaying recipe ingredients with availability status
    public class RecipeIngredientDisplayItem
    {
        public Ingredient Ingredient { get; set; } = null!;
        public decimal QuantityNeeded { get; set; }
        public decimal TotalCost { get; set; }
        public bool IsAvailable { get; set; }
    }
}
