using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using JollibeeERP.Services;
using JollibeeERP.Views.Shared;

namespace JollibeeERP.Views.Customer
{
    public partial class KioskWindow : Window
    {
        private readonly InventoryService _inventoryService;
        private readonly OrderService _orderService;
        private List<KioskMenuItem> allMenuItems;
        private List<KioskMenuItem> filteredMenuItems;
        private List<KioskCartItem> cartItems;
        private string currentCategory = "All";

        public KioskWindow()
        {
            InitializeComponent();
            _inventoryService = ServiceProvider.GetInventoryService();
            _orderService = ServiceProvider.GetOrderService();
            allMenuItems = new List<KioskMenuItem>();
            filteredMenuItems = new List<KioskMenuItem>();
            cartItems = new List<KioskCartItem>();
            Loaded += KioskWindow_Loaded;
        }

        private async void KioskWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadMenuItemsAsync();
            ApplyFilters();
        }

        private async Task LoadMenuItemsAsync()
        {
            try
            {
                var items = await _inventoryService.GetAllMenuItemsAsync();
                allMenuItems.Clear();
                
                foreach (var item in items.Where(m => m.Available))
                {
                    allMenuItems.Add(new KioskMenuItem
                    {
                        Name = item.Name,
                        Description = item.Description ?? "Delicious food item",
                        Price = item.Price,
                        Category = item.Category,
                        Icon = GetCategoryIcon(item.Category),
                        ImageData = item.ImageData
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading menu: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetCategoryIcon(string category)
        {
            return category switch
            {
                "Chicken" => "🍗",
                "Chicken / Fried Chicken" => "🍗",
                "Chicken / Fried Chicken (Chickenjoy)" => "🍗",
                "Burgers" => "🍔",
                "Rice" => "🍚",
                "Rice Meals" => "🍚",
                "Spaghetti" => "🍝",
                "Pasta" => "🍝",
                "Palabok" => "🍝",
                "Spaghetti & Pasta" => "🍝",
                "Family / Bucket / Share Meals" => "🍱",
                "Sides" => "🍟",
                "Sides & Snacks" => "🍟",
                "Desserts" => "🥧",
                "Desserts & Pies" => "🥧",
                "Drinks" => "🥤",
                "Drinks & Beverages" => "🥤",
                "Breakfast" => "🍳",
                _ => "🍽️"
            };
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            var menuItem = button?.Tag as KioskMenuItem;

            if (menuItem != null)
            {
                var existingItem = cartItems.FirstOrDefault(c => c.Name == menuItem.Name);
                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    cartItems.Add(new KioskCartItem
                    {
                        Name = menuItem.Name,
                        Price = menuItem.Price,
                        Quantity = 1
                    });
                }

                UpdateCartDisplay();
                UpdateCartPanel();
            }
        }

        private void UpdateCartDisplay()
        {
            var totalItems = cartItems.Sum(c => c.Quantity);
            
            // Update badge
            CartBadgeText.Text = totalItems.ToString();
            CartBadge.Visibility = totalItems > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Category_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            currentCategory = button?.Tag?.ToString() ?? "All";

            // Update button styles
            UpdateCategoryButtons(button);

            // Update section title
            SectionTitle.Text = currentCategory == "All" ? "All Menu" : currentCategory;

            ApplyFilters();
        }

        private void UpdateCategoryButtons(System.Windows.Controls.Button selectedButton)
        {
            // Reset all category buttons
            var parent = selectedButton.Parent as System.Windows.Controls.StackPanel;
            if (parent != null)
            {
                foreach (var child in parent.Children)
                {
                    if (child is System.Windows.Controls.Button btn)
                    {
                        btn.Background = System.Windows.Media.Brushes.Transparent;
                        btn.Foreground = System.Windows.Media.Brushes.White;
                    }
                }
            }

            // Highlight selected button
            selectedButton.Background = System.Windows.Media.Brushes.White;
            selectedButton.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(229, 57, 53));
        }

        private void ApplyFilters()
        {
            var searchText = SearchBox?.Text?.ToLower() ?? "";

            filteredMenuItems = allMenuItems.Where(item =>
            {
                // Category filter
                bool categoryMatch = currentCategory == "All" || item.Category == currentCategory;

                // Search filter
                bool searchMatch = string.IsNullOrEmpty(searchText) ||
                                   item.Name.ToLower().Contains(searchText) ||
                                   item.Description.ToLower().Contains(searchText);

                return categoryMatch && searchMatch;
            }).ToList();

            KioskMenuControl.ItemsSource = filteredMenuItems;
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            CartOverlay.Visibility = Visibility.Visible;
            UpdateCartPanel();
        }

        private void CloseCart_Click(object sender, RoutedEventArgs e)
        {
            CartOverlay.Visibility = Visibility.Collapsed;
        }

        private void CartPanel_Click(object sender, MouseButtonEventArgs e)
        {
            // Prevent closing when clicking inside the cart panel
            e.Handled = true;
        }

        private void UpdateCartPanel()
        {
            CartItemsPanel.Children.Clear();

            if (cartItems.Count == 0)
            {
                EmptyCartText.Visibility = Visibility.Visible;
            }
            else
            {
                EmptyCartText.Visibility = Visibility.Collapsed;

                foreach (var item in cartItems)
                {
                    var itemBorder = new System.Windows.Controls.Border
                    {
                        Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(250, 250, 250)),
                        CornerRadius = new CornerRadius(8),
                        Padding = new Thickness(15),
                        Margin = new Thickness(0, 0, 0, 10)
                    };

                    var grid = new System.Windows.Controls.Grid();
                    grid.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = System.Windows.GridLength.Auto });
                    grid.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = System.Windows.GridLength.Auto });

                    // Item name and price
                    var nameText = new System.Windows.Controls.TextBlock
                    {
                        Text = item.Name,
                        FontSize = 16,
                        FontWeight = System.Windows.FontWeights.SemiBold,
                        Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(33, 33, 33))
                    };
                    System.Windows.Controls.Grid.SetRow(nameText, 0);
                    grid.Children.Add(nameText);

                    // Quantity and total
                    var bottomGrid = new System.Windows.Controls.Grid();
                    bottomGrid.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition { Width = new System.Windows.GridLength(1, System.Windows.GridUnitType.Star) });
                    bottomGrid.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition { Width = System.Windows.GridLength.Auto });

                    var quantityPanel = new System.Windows.Controls.StackPanel
                    {
                        Orientation = System.Windows.Controls.Orientation.Horizontal,
                        Margin = new Thickness(0, 10, 0, 0)
                    };

                    var minusBtn = new System.Windows.Controls.Button
                    {
                        Content = "-",
                        Width = 30,
                        Height = 30,
                        Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(229, 57, 53)),
                        Foreground = System.Windows.Media.Brushes.White,
                        BorderThickness = new Thickness(0),
                        FontWeight = System.Windows.FontWeights.Bold,
                        Cursor = System.Windows.Input.Cursors.Hand,
                        Tag = item
                    };
                    minusBtn.Click += (s, ev) =>
                    {
                        var cartItem = (s as System.Windows.Controls.Button)?.Tag as KioskCartItem;
                        if (cartItem != null && cartItem.Quantity > 1)
                        {
                            cartItem.Quantity--;
                            UpdateCartDisplay();
                            UpdateCartPanel();
                        }
                    };

                    var qtyText = new System.Windows.Controls.TextBlock
                    {
                        Text = item.Quantity.ToString(),
                        FontSize = 16,
                        FontWeight = System.Windows.FontWeights.Bold,
                        Margin = new Thickness(15, 0, 15, 0),
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    var plusBtn = new System.Windows.Controls.Button
                    {
                        Content = "+",
                        Width = 30,
                        Height = 30,
                        Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(229, 57, 53)),
                        Foreground = System.Windows.Media.Brushes.White,
                        BorderThickness = new Thickness(0),
                        FontWeight = System.Windows.FontWeights.Bold,
                        Cursor = System.Windows.Input.Cursors.Hand,
                        Tag = item
                    };
                    plusBtn.Click += (s, ev) =>
                    {
                        var cartItem = (s as System.Windows.Controls.Button)?.Tag as KioskCartItem;
                        if (cartItem != null)
                        {
                            cartItem.Quantity++;
                            UpdateCartDisplay();
                            UpdateCartPanel();
                        }
                    };

                    var removeBtn = new System.Windows.Controls.Button
                    {
                        Content = "🗑️",
                        Width = 30,
                        Height = 30,
                        Background = System.Windows.Media.Brushes.Transparent,
                        BorderThickness = new Thickness(0),
                        Cursor = System.Windows.Input.Cursors.Hand,
                        Margin = new Thickness(10, 0, 0, 0),
                        Tag = item
                    };
                    removeBtn.Click += (s, ev) =>
                    {
                        var cartItem = (s as System.Windows.Controls.Button)?.Tag as KioskCartItem;
                        if (cartItem != null)
                        {
                            cartItems.Remove(cartItem);
                            UpdateCartDisplay();
                            UpdateCartPanel();
                        }
                    };

                    quantityPanel.Children.Add(minusBtn);
                    quantityPanel.Children.Add(qtyText);
                    quantityPanel.Children.Add(plusBtn);
                    quantityPanel.Children.Add(removeBtn);

                    System.Windows.Controls.Grid.SetColumn(quantityPanel, 0);
                    bottomGrid.Children.Add(quantityPanel);

                    var totalText = new System.Windows.Controls.TextBlock
                    {
                        Text = $"₱{item.Total:F2}",
                        FontSize = 16,
                        FontWeight = System.Windows.FontWeights.Bold,
                        Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(229, 57, 53)),
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(0, 10, 0, 0)
                    };
                    System.Windows.Controls.Grid.SetColumn(totalText, 1);
                    bottomGrid.Children.Add(totalText);

                    System.Windows.Controls.Grid.SetRow(bottomGrid, 1);
                    grid.Children.Add(bottomGrid);

                    itemBorder.Child = grid;
                    CartItemsPanel.Children.Add(itemBorder);
                }
            }

            // Update totals
            var subtotal = cartItems.Sum(c => c.Total);
            var tax = subtotal * 0.12m;
            var total = subtotal + tax;

            CartSubtotalText.Text = $"₱{subtotal:F2}";
            CartTaxText.Text = $"₱{tax:F2}";
            CartTotalText.Text = $"₱{total:F2}";
        }

        private void ClearCart_Click(object sender, RoutedEventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Cart is already empty!", "Empty Cart", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show("Clear all items from cart?", "Clear Cart", 
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                cartItems.Clear();
                UpdateCartDisplay();
                UpdateCartPanel();
            }
        }

        private async void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Your cart is empty! Please add items first.", "Empty Cart", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Close cart panel
            CartOverlay.Visibility = Visibility.Collapsed;

            var nameInput = KioskCustomerNameTextBox.Text;
            var customerName = string.IsNullOrWhiteSpace(nameInput)
                ? "Kiosk Customer"
                : nameInput.Trim();

            var selectedOrderTypeItem = KioskOrderTypeComboBox.SelectedItem as ComboBoxItem;
            var selectedOrderTypeText = selectedOrderTypeItem?.Content?.ToString() ?? "Dine In";
            var orderTypeForDb = selectedOrderTypeText == "Take Out" ? "takeout" : "dine_in";
            var orderTypeForReceipt = selectedOrderTypeText;

            var orderSummary = string.Join("\n", cartItems.Select(c => $"• {c.Name} x{c.Quantity} - ₱{c.Total:F2}"));
            var subtotal = cartItems.Sum(c => c.Total);
            var tax = subtotal * 0.12m;
            var total = subtotal + tax;

            var result = MessageBox.Show(
                $"ORDER SUMMARY\n\n{orderSummary}\n\nSubtotal: ₱{subtotal:F2}\nTax (12%): ₱{tax:F2}\nTotal: ₱{total:F2}\n\nProceed to payment?",
                "Checkout",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var orderNumber = $"K{DateTime.Now:yyyyMMddHHmmss}";
                
                // Save order to database
                var saveResult = await SaveOrderToDatabase(orderNumber, subtotal, tax, total, customerName, orderTypeForDb);
                
                if (!saveResult.Success)
                {
                    MessageBox.Show(
                        $"⚠️ Warning: Order may not be saved to database.\n\n{saveResult.Message}",
                        "Warning",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }

                // Create receipt data
                var receiptData = new ReceiptData
                {
                    ReceiptNumber = orderNumber,
                    Date = DateTime.Now,
                    Cashier = "Kiosk",
                    OrderType = orderTypeForReceipt,
                    Items = cartItems.Select(item => new Shared.ReceiptItem
                    {
                        Name = item.Name,
                        Quantity = item.Quantity,
                        Price = item.Price
                    }).ToList(),
                    Subtotal = subtotal,
                    Tax = tax,
                    Total = total,
                    PaymentMethod = "Cash (Counter Payment)",
                    AmountPaid = total,
                    Change = 0
                };

                // Show receipt dialog
                var receiptDialog = new ReceiptDialog(receiptData);
                receiptDialog.ShowDialog();

                cartItems.Clear();
                UpdateCartDisplay();
                UpdateCartPanel();
            }
        }

        private async Task<(bool Success, string Message)> SaveOrderToDatabase(string orderNumber, decimal subtotal, decimal tax, decimal total, string customerName, string orderType)
        {
            try
            {
                // Get all menu items from database to match cart items
                var dbMenuItems = await _inventoryService.GetAllMenuItemsAsync();
                
                // Build order items list
                var orderItems = new List<(Models.MenuItem Item, int Quantity)>();
                foreach (var cartItem in cartItems)
                {
                    // Find matching menu item in database
                    var dbMenuItem = dbMenuItems.FirstOrDefault(m => m.Name == cartItem.Name);
                    if (dbMenuItem != null)
                    {
                        orderItems.Add((dbMenuItem, cartItem.Quantity));
                    }
                }

                if (orderItems.Count == 0)
                {
                    return (false, "No valid menu items found in cart.");
                }

                // Create order using OrderService
                var result = await _orderService.CreateOrderAsync(
                    orderItems,
                    customerName,
                    orderType,
                    "cash",
                    null // Kiosk orders have no user
                );

                return (result.Success, result.Message);
            }
            catch (Exception ex)
            {
                return (false, $"Error saving order: {ex.Message}");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var userPortal = new UserPortalWindow();
            userPortal.Show();
            this.Close();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            var userPortal = new UserPortalWindow();
            userPortal.Show();
            this.Close();
        }
    }

    public class KioskMenuItem
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public string Icon { get; set; }
        public byte[]? ImageData { get; set; }
    }

    public class KioskCartItem
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Price * Quantity;
    }
}
