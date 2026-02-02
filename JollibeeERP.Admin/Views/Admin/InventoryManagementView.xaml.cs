using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class InventoryManagementView : Page
    {
        private readonly InventoryService _inventoryService;
        private readonly RecipeService _recipeService;
        
        private ObservableCollection<Ingredient> allItems;
        private ObservableCollection<Ingredient> filteredItems;
        
        private ObservableCollection<Recipe> allRecipes;
        private ObservableCollection<Models.MenuItem> allMenuItems;
        private ObservableCollection<Models.MenuItem> filteredMenuItems;

        public InventoryManagementView()
        {
            InitializeComponent();
            _inventoryService = ServiceProvider.GetInventoryService();
            _recipeService = ServiceProvider.GetRecipeService();
            
            allItems = new ObservableCollection<Ingredient>();
            filteredItems = new ObservableCollection<Ingredient>();
            allRecipes = new ObservableCollection<Recipe>();
            allMenuItems = new ObservableCollection<Models.MenuItem>();
            filteredMenuItems = new ObservableCollection<Models.MenuItem>();
            
            Loaded += InventoryManagementView_Loaded;
        }

        private async void InventoryManagementView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadInventoryAsync();
            await LoadRecipesAsync();
            await LoadMenuItemsAsync();
        }

        private async Task LoadInventoryAsync()
        {
            try
            {
                var inventoryService = ServiceProvider.GetInventoryService();
                var ingredients = await inventoryService.GetAllIngredientsAsync();
                allItems.Clear();
                foreach (var ingredient in ingredients)
                {
                    allItems.Add(ingredient);
                }

                filteredItems.Clear();
                foreach (var ingredient in allItems)
                {
                    filteredItems.Add(ingredient);
                }

                InventoryDataGrid.ItemsSource = filteredItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading inventory: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = SearchTextBox.Text.ToLower();
            var filtered = allItems.Where(item =>
                item.Name.ToLower().Contains(searchText) ||
                item.IngredientCode.ToLower().Contains(searchText) ||
                (item.Category?.ToLower().Contains(searchText) ?? false)
            ).ToList();

            filteredItems.Clear();
            foreach (var item in filtered)
            {
                filteredItems.Add(item);
            }
        }

        private async void AddItem_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddInventoryDialog();
            if (dialog.ShowDialog() == true)
            {
                var newItem = new Ingredient
                {
                    IngredientCode = dialog.ItemCode,
                    Name = dialog.ItemName,
                    Category = dialog.Category,
                    StockQuantity = dialog.Quantity,
                    Unit = dialog.Unit,
                    ReorderPoint = dialog.ReorderLevel,
                    UnitCost = dialog.UnitCost
                };

                var result = await _inventoryService.AddIngredientAsync(newItem);
                if (result.Success)
                {
                    await LoadInventoryAsync();
                    MessageBox.Show("Inventory item added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new InventoryReportDialog(allItems.ToList());
            dialog.ShowDialog();
        }

        private async void EditItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Ingredient item)
            {
                var dialog = new EditInventoryDialog(item);
                if (dialog.ShowDialog() == true)
                {
                    item.Name = dialog.ItemName;
                    item.Category = dialog.Category;
                    item.StockQuantity = dialog.Quantity;
                    item.Unit = dialog.Unit;
                    item.ReorderPoint = dialog.ReorderLevel;
                    item.UnitCost = dialog.UnitCost;
                    
                    var result = await _inventoryService.UpdateIngredientAsync(item);
                    if (result.Success)
                    {
                        await LoadInventoryAsync();
                        MessageBox.Show("Item updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private async void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Ingredient item)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete {item.Name}?",
                    "Delete Item",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    var success = await _inventoryService.DeleteIngredientAsync(item.IngredientId);
                    if (success)
                    {
                        await LoadInventoryAsync();
                        MessageBox.Show("Item deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete item.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // RECIPES TAB
        private async Task LoadRecipesAsync()
        {
            try
            {
                var recipeService = ServiceProvider.GetRecipeService();
                var recipes = await recipeService.GetRecipesAsync();
                allRecipes.Clear();
                foreach (var recipe in recipes)
                {
                    allRecipes.Add(recipe);
                }
                RecipesDataGrid.ItemsSource = allRecipes;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading recipes: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddRecipe_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddRecipeDialog();
            if (dialog.ShowDialog() == true)
            {
                _ = LoadRecipesAsync();
            }
        }

        private void ViewRecipe_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Recipe recipe)
            {
                var dialog = new ViewRecipeDialog(recipe);
                dialog.ShowDialog();
            }
        }

        private async void DeleteRecipe_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Recipe recipe)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete '{recipe.Name}'?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _recipeService.DeleteRecipeAsync(recipe.RecipeId);
                        await LoadRecipesAsync();
                        MessageBox.Show("Recipe deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting recipe: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private async void EditRecipe_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Recipe recipe)
            {
                var dialog = new AddRecipeDialog(recipe);
                if (dialog.ShowDialog() == true)
                {
                    await LoadRecipesAsync();
                }
            }
        }

        // MENU TAB
        private async Task LoadMenuItemsAsync()
        {
            try
            {
                var inventoryService = ServiceProvider.GetInventoryService();
                var menuItems = await inventoryService.GetAllMenuItemsAsync();
                allMenuItems.Clear();
                filteredMenuItems.Clear();
                foreach (var item in menuItems)
                {
                    allMenuItems.Add(item);
                    filteredMenuItems.Add(item);
                }
                MenuDataGrid.ItemsSource = filteredMenuItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading menu items: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CategoryFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (filteredMenuItems == null || allMenuItems == null)
                return;

            var selectedCategory = (CategoryFilterComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            filteredMenuItems.Clear();

            foreach (var item in allMenuItems)
            {
                if (selectedCategory == "All Categories" || item.Category == selectedCategory)
                {
                    filteredMenuItems.Add(item);
                }
            }
        }

        private void AddMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddMenuItemDialog();
            if (dialog.ShowDialog() == true)
            {
                _ = LoadMenuItemsAsync();
            }
        }

        private async void EditMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is JollibeeERP.Models.MenuItem menuItem)
            {
                var dialog = new AddMenuItemDialog(menuItem);
                if (dialog.ShowDialog() == true)
                {
                    await LoadMenuItemsAsync();
                }
            }
        }

        private async void DeleteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is JollibeeERP.Models.MenuItem menuItem)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete menu item '{menuItem.Name}'?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var success = await _inventoryService.DeleteMenuItemAsync(menuItem.MenuItemId);
                        if (success)
                        {
                            await LoadMenuItemsAsync();
                            MessageBox.Show("Menu item deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete menu item.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting menu item: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}
