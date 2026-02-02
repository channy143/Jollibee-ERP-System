using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class AddRecipeDialog : Window
    {
        private readonly InventoryService _inventoryService;
        private readonly RecipeService _recipeService;
        private readonly Recipe? _recipeToEdit;
        private readonly bool _isEdit;

        private ObservableCollection<Ingredient> allIngredients;
        private ObservableCollection<Ingredient> filteredIngredients;
        private ObservableCollection<RecipeIngredientItem> selectedIngredients;

        public AddRecipeDialog()
        {
            InitializeComponent();
            _inventoryService = ServiceProvider.GetInventoryService();
            _recipeService = ServiceProvider.GetRecipeService();
            
            allIngredients = new ObservableCollection<Ingredient>();
            filteredIngredients = new ObservableCollection<Ingredient>();
            selectedIngredients = new ObservableCollection<RecipeIngredientItem>();
            
            AvailableIngredientsListBox.ItemsSource = filteredIngredients;
            SelectedIngredientsDataGrid.ItemsSource = selectedIngredients;
            
            Loaded += AddRecipeDialog_Loaded;
        }

        public AddRecipeDialog(Recipe recipeToEdit) : this()
        {
            _isEdit = true;
            _recipeToEdit = recipeToEdit;

            RecipeCodeTextBox.Text = recipeToEdit.RecipeCode;
            RecipeNameTextBox.Text = recipeToEdit.Name;
            PrepTimeTextBox.Text = (recipeToEdit.PreparationTime ?? 0).ToString();
            DescriptionTextBox.Text = recipeToEdit.Description ?? string.Empty;

            selectedIngredients.Clear();
            foreach (var ri in recipeToEdit.RecipeIngredients)
            {
                selectedIngredients.Add(new RecipeIngredientItem
                {
                    Ingredient = ri.Ingredient,
                    Quantity = ri.QuantityNeeded
                });
            }

            UpdateTotalCost();
            
            Title = "Edit Recipe";
            HeaderTitleTextBlock.Text = "📝 Edit Recipe";
            HeaderSubtitleTextBlock.Text = "Update this recipe's details and ingredients";
            PrimaryActionButton.Content = "Save Changes";
        }

        private async void AddRecipeDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadIngredientsAsync();
        }

        private async Task LoadIngredientsAsync()
        {
            try
            {
                var ingredients = await _inventoryService.GetAllIngredientsAsync();
                allIngredients.Clear();
                filteredIngredients.Clear();
                
                foreach (var ingredient in ingredients)
                {
                    allIngredients.Add(ingredient);
                    filteredIngredients.Add(ingredient);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading ingredients: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void IngredientSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = IngredientSearchBox.Text.ToLower();
            filteredIngredients.Clear();
            
            foreach (var ingredient in allIngredients)
            {
                if (ingredient.Name.ToLower().Contains(searchText) || 
                    ingredient.IngredientCode.ToLower().Contains(searchText))
                {
                    filteredIngredients.Add(ingredient);
                }
            }
        }

        private void AddIngredient_Click(object sender, RoutedEventArgs e)
        {
            if (AvailableIngredientsListBox.SelectedItem == null)
            {
                MessageBox.Show("Please select an ingredient first.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AddToRecipe_Click(sender, e);
        }

        private void AddToRecipe_Click(object sender, RoutedEventArgs e)
        {
            var selectedIngredient = AvailableIngredientsListBox.SelectedItem as Ingredient;
            if (selectedIngredient == null)
            {
                ValidationMessageTextBlock.Text = "Please select an ingredient from the list.";
                return;
            }

            if (!decimal.TryParse(QuantityTextBox.Text, out decimal quantity) || quantity <= 0)
            {
                ValidationMessageTextBlock.Text = "Please enter a valid quantity greater than 0.";
                return;
            }

            // Check if ingredient already added
            var existing = selectedIngredients.FirstOrDefault(si => si.Ingredient.IngredientId == selectedIngredient.IngredientId);
            if (existing != null)
            {
                ValidationMessageTextBlock.Text = "This ingredient is already added. Remove it first to change the quantity.";
                return;
            }

            // Add to selected ingredients
            var recipeIngredient = new RecipeIngredientItem
            {
                Ingredient = selectedIngredient,
                Quantity = quantity
            };
            selectedIngredients.Add(recipeIngredient);

            // Clear validation message and reset quantity
            ValidationMessageTextBlock.Text = string.Empty;
            QuantityTextBox.Text = "1.00";
            AvailableIngredientsListBox.SelectedItem = null;

            UpdateTotalCost();
        }

        private void RemoveIngredient_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.DataContext as RecipeIngredientItem;
            
            if (item != null)
            {
                selectedIngredients.Remove(item);
                UpdateTotalCost();
            }
        }

        private void UpdateTotalCost()
        {
            decimal totalCost = selectedIngredients.Sum(si => si.TotalCost);
            TotalCostTextBlock.Text = $"₱{totalCost:N2}";
        }

        private async void CreateRecipe_Click(object sender, RoutedEventArgs e)
        {
            ValidationMessageTextBlock.Text = string.Empty;

            // Validate recipe code
            if (string.IsNullOrWhiteSpace(RecipeCodeTextBox.Text))
            {
                ValidationMessageTextBlock.Text = "Recipe code is required.";
                RecipeCodeTextBox.Focus();
                return;
            }

            // Validate recipe name
            if (string.IsNullOrWhiteSpace(RecipeNameTextBox.Text))
            {
                ValidationMessageTextBlock.Text = "Recipe name is required.";
                RecipeNameTextBox.Focus();
                return;
            }

            // Validate preparation time
            if (!int.TryParse(PrepTimeTextBox.Text, out int prepTime) || prepTime < 0)
            {
                ValidationMessageTextBlock.Text = "Please enter a valid preparation time.";
                PrepTimeTextBox.Focus();
                return;
            }

            // Validate ingredients
            if (selectedIngredients.Count == 0)
            {
                ValidationMessageTextBlock.Text = "Please add at least one ingredient to the recipe.";
                return;
            }

            try
            {
                // Create ingredient list
                var ingredients = selectedIngredients
                    .Select(si => (si.Ingredient.IngredientId, si.Quantity))
                    .ToList();

                if (_isEdit && _recipeToEdit != null)
                {
                    _recipeToEdit.RecipeCode = RecipeCodeTextBox.Text.Trim();
                    _recipeToEdit.Name = RecipeNameTextBox.Text.Trim();
                    _recipeToEdit.Description = DescriptionTextBox.Text.Trim();
                    _recipeToEdit.PreparationTime = prepTime;

                    await _recipeService.UpdateRecipeAsync(_recipeToEdit, ingredients);

                    MessageBox.Show(
                        $"Recipe '{_recipeToEdit.Name}' updated successfully!",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    // Create recipe object
                    var recipe = new Recipe
                    {
                        RecipeCode = RecipeCodeTextBox.Text.Trim(),
                        Name = RecipeNameTextBox.Text.Trim(),
                        Description = DescriptionTextBox.Text.Trim(),
                        PreparationTime = prepTime
                    };

                    // Save to database
                    await _recipeService.CreateRecipeAsync(recipe, ingredients);

                    MessageBox.Show(
                        $"Recipe '{recipe.Name}' created successfully!",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                // Drill down to the innermost exception so we can see the real EF/MySQL error
                var root = ex;
                while (root.InnerException != null)
                {
                    root = root.InnerException;
                }

                var message = root.Message;

                // Provide a clearer message for duplicate recipe codes
                var lowered = message.ToLower();
                if (lowered.Contains("duplicate entry") && lowered.Contains("recipe_code"))
                {
                    message = "Recipe code already exists. Please use a unique recipe code.";
                }

                ValidationMessageTextBlock.Text = $"Error: {message}";
                MessageBox.Show(
                    $"Failed to create recipe: {message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

    // Helper class for displaying recipe ingredients in the grid
    public class RecipeIngredientItem
    {
        public Ingredient Ingredient { get; set; } = null!;
        public decimal Quantity { get; set; }
        public decimal TotalCost => Quantity * Ingredient.CostPerUnit;
    }
}
