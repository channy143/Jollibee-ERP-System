using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using Microsoft.Win32;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class AddMenuItemDialog : Window
    {
        private readonly InventoryService _inventoryService;
        private readonly RecipeService _recipeService;
        private readonly JollibeeERP.Models.MenuItem? _menuItemToEdit;
        private readonly bool _isEdit;
        private byte[]? _imageData;

        public AddMenuItemDialog()
        {
            InitializeComponent();
            _inventoryService = ServiceProvider.GetInventoryService();
            _recipeService = ServiceProvider.GetRecipeService();
            
            Loaded += AddMenuItemDialog_Loaded;
        }

        public AddMenuItemDialog(JollibeeERP.Models.MenuItem menuItemToEdit) : this()
        {
            _isEdit = true;
            _menuItemToEdit = menuItemToEdit;

            ItemCodeTextBox.Text = menuItemToEdit.ItemCode;
            ItemNameTextBox.Text = menuItemToEdit.Name;
            PriceTextBox.Text = menuItemToEdit.Price.ToString("0.00");
            AvailableCheckBox.IsChecked = menuItemToEdit.Available;
            DescriptionTextBox.Text = menuItemToEdit.Description ?? string.Empty;

            // Select category
            foreach (var item in CategoryComboBox.Items)
            {
                if (item is System.Windows.Controls.ComboBoxItem comboItem &&
                    string.Equals(comboItem.Content?.ToString(), menuItemToEdit.Category, StringComparison.OrdinalIgnoreCase))
                {
                    CategoryComboBox.SelectedItem = comboItem;
                    break;
                }
            }

            // Preserve existing image data unless user selects a new one
            _imageData = menuItemToEdit.ImageData;
            
            Title = "Edit Menu Item";
            HeaderTitleTextBlock.Text = "🍔 Edit Menu Item";
            HeaderSubtitleTextBlock.Text = "Update this menu item's details";
            PrimaryActionButton.Content = "Save Changes";
        }

        private async void AddMenuItemDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadRecipesAsync();
        }

        private async Task LoadRecipesAsync()
        {
            try
            {
                var recipes = await _recipeService.GetRecipesAsync();
                
                // Clear existing items except the "No Recipe" option
                while (RecipeComboBox.Items.Count > 1)
                {
                    RecipeComboBox.Items.RemoveAt(1);
                }
                
                // Add recipes to combobox
                foreach (var recipe in recipes)
                {
                    RecipeComboBox.Items.Add(recipe);

                    if (_isEdit && _menuItemToEdit != null && _menuItemToEdit.RecipeId == recipe.RecipeId)
                    {
                        RecipeComboBox.SelectedItem = recipe;
                    }
                }

                if (_isEdit && _menuItemToEdit != null && _menuItemToEdit.RecipeId == null)
                {
                    RecipeComboBox.SelectedIndex = 0; // -- No Recipe --
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading recipes: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void AddMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ValidationMessageTextBlock.Text = string.Empty;

            // Validate item code
            if (string.IsNullOrWhiteSpace(ItemCodeTextBox.Text))
            {
                ValidationMessageTextBlock.Text = "Item code is required.";
                ItemCodeTextBox.Focus();
                return;
            }

            // Validate item name
            if (string.IsNullOrWhiteSpace(ItemNameTextBox.Text))
            {
                ValidationMessageTextBlock.Text = "Item name is required.";
                ItemNameTextBox.Focus();
                return;
            }

            // Validate category
            if (CategoryComboBox.SelectedItem == null)
            {
                ValidationMessageTextBlock.Text = "Please select a category.";
                CategoryComboBox.Focus();
                return;
            }

            // Validate price
            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price < 0)
            {
                ValidationMessageTextBlock.Text = "Please enter a valid price.";
                PriceTextBox.Focus();
                return;
            }

            try
            {
                // Refresh image data from selected file path (if any)
                if (!string.IsNullOrWhiteSpace(ImagePathTextBox.Text) && File.Exists(ImagePathTextBox.Text))
                {
                    _imageData = File.ReadAllBytes(ImagePathTextBox.Text);
                }

                var debugLength = _imageData?.Length ?? 0;
                MessageBox.Show($"DEBUG image bytes length: {debugLength}", "Debug", MessageBoxButton.OK, MessageBoxImage.Information);

                // Get selected recipe ID (if any)
                int? recipeId = null;
                if (RecipeComboBox.SelectedIndex > 0 && RecipeComboBox.SelectedItem is Recipe recipe)
                {
                    recipeId = recipe.RecipeId;
                }

                if (_isEdit && _menuItemToEdit != null)
                {
                    _menuItemToEdit.ItemCode = ItemCodeTextBox.Text.Trim();
                    _menuItemToEdit.Name = ItemNameTextBox.Text.Trim();
                    _menuItemToEdit.Category = (CategoryComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Other";
                    _menuItemToEdit.Price = price;
                    _menuItemToEdit.RecipeId = recipeId;
                    _menuItemToEdit.Available = AvailableCheckBox.IsChecked ?? true;
                    _menuItemToEdit.Description = DescriptionTextBox.Text.Trim();
                    _menuItemToEdit.ImageData = _imageData;

                    var result = await _inventoryService.UpdateMenuItemAsync(_menuItemToEdit);

                    if (result.Success)
                    {
                        MessageBox.Show(
                            $"Menu item '{_menuItemToEdit.Name}' updated successfully!",
                            "Success",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        ValidationMessageTextBlock.Text = result.Message;
                        MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    // Create menu item object
                    var menuItem = new JollibeeERP.Models.MenuItem
                    {
                        ItemCode = ItemCodeTextBox.Text.Trim(),
                        Name = ItemNameTextBox.Text.Trim(),
                        Category = (CategoryComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Other",
                        Price = price,
                        RecipeId = recipeId,
                        Available = AvailableCheckBox.IsChecked ?? true,
                        Description = DescriptionTextBox.Text.Trim(),
                        ImageData = _imageData
                    };

                    // Save to database
                    var result = await _inventoryService.AddMenuItemAsync(menuItem);
                    
                    if (result.Success)
                    {
                        MessageBox.Show(
                            $"Menu item '{menuItem.Name}' added successfully!\n\n" +
                            "This item is now available in:\n" +
                            "• Admin POS Terminal\n" +
                            "• Admin Kiosk\n" +
                            "• Customer POS\n" +
                            "• Customer Kiosk",
                            "Success",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        ValidationMessageTextBlock.Text = result.Message;
                        MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                ValidationMessageTextBlock.Text = $"Error: {ex.Message}";
                MessageBox.Show(
                    $"Failed to add menu item: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BrowseImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select Menu Item Image",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.webp|All Files|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var filePath = dialog.FileName;
                    ImagePathTextBox.Text = filePath;
                    _imageData = File.ReadAllBytes(filePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    _imageData = null;
                    ImagePathTextBox.Text = string.Empty;
                }
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
