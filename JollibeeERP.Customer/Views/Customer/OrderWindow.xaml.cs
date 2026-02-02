using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using JollibeeERP.Services;
using JollibeeERP.Views.Shared;

namespace JollibeeERP.Views.Customer
{
    public partial class OrderWindow : Window
    {
        private readonly InventoryService _inventoryService;
        private readonly OrderService _orderService;
        private ObservableCollection<MenuItem> menuItems;
        private ObservableCollection<CartItem> cartItems;

        public OrderWindow()
        {
            InitializeComponent();
            _inventoryService = ServiceProvider.GetInventoryService();
            _orderService = ServiceProvider.GetOrderService();
            menuItems = new ObservableCollection<MenuItem>();
            cartItems = new ObservableCollection<CartItem>();
            CartItemsControl.ItemsSource = cartItems;
            Loaded += OrderWindow_Loaded;
        }

        private async void OrderWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadMenuItemsAsync();
            LoadCategory("All");
        }

        private async Task LoadMenuItemsAsync()
        {
            try
            {
                var items = await _inventoryService.GetAllMenuItemsAsync();
                menuItems.Clear();
                
                foreach (var item in items.Where(m => m.Available))
                {
                    menuItems.Add(new MenuItem
                    {
                        Name = item.Name,
                        Description = item.Description ?? "Delicious food item",
                        Price = item.Price,
                        Icon = GetCategoryIcon(item.Category),
                        Category = item.Category,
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

        private void LoadCategory(string category)
        {
            if (category == "All")
            {
                MenuItemsControl.ItemsSource = menuItems;
            }
            else
            {
                var filtered = menuItems.Where(m => m.Category == category).ToList();
                MenuItemsControl.ItemsSource = filtered;
            }
        }

        private void CategoryButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var category = button.Tag.ToString();
            LoadCategory(category);
        }

        private void MenuItem_Click(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var menuItem = border.DataContext as MenuItem;
            
            var existingItem = cartItems.FirstOrDefault(c => c.Name == menuItem.Name);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cartItems.Add(new CartItem
                {
                    Name = menuItem.Name,
                    Price = menuItem.Price,
                    Quantity = 1
                });
            }
            
            UpdateCartSummary();
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var cartItem = button.Tag as CartItem;
            cartItem.Quantity++;
            UpdateCartSummary();
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var cartItem = button.Tag as CartItem;
            if (cartItem.Quantity > 1)
            {
                cartItem.Quantity--;
            }
            else
            {
                cartItems.Remove(cartItem);
            }
            UpdateCartSummary();
        }

        private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var cartItem = button.Tag as CartItem;
            cartItems.Remove(cartItem);
            UpdateCartSummary();
        }

        private void UpdateCartSummary()
        {
            var subtotal = cartItems.Sum(c => c.Total);
            var tax = subtotal * 0.12m;
            var total = subtotal + tax;

            ItemCountText.Text = $"{cartItems.Sum(c => c.Quantity)} items";
            SubtotalText.Text = $"₱{subtotal:F2}";
            TaxText.Text = $"₱{tax:F2}";
            TotalText.Text = $"₱{total:F2}";
        }

        private async void PlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Your cart is empty! Please add items to your order.", 
                    "Empty Cart", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var customerNameInput = CustomerNameTextBox.Text;
            var customerName = string.IsNullOrWhiteSpace(customerNameInput)
                ? "Walk-in Customer"
                : customerNameInput.Trim();

            var selectedOrderTypeItem = OrderTypeComboBox.SelectedItem as ComboBoxItem;
            var selectedOrderTypeText = selectedOrderTypeItem?.Content?.ToString() ?? "Take Out";
            var orderTypeForDb = selectedOrderTypeText == "Dine In" ? "dine_in" : "takeout";
            var orderTypeForReceipt = selectedOrderTypeText;

            var subtotal = cartItems.Sum(c => c.Total);
            var tax = subtotal * 0.12m;
            var total = subtotal + tax;
            var orderSummary = string.Join("\n", cartItems.Select(c => $"• {c.Name} x{c.Quantity} - ₱{c.Total:F2}"));

            var result = MessageBox.Show(
                $"Order Summary:\n\n{orderSummary}\n\nTotal: ₱{total:F2}\n\nConfirm your order?",
                "Confirm Order",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var orderNumber = $"JB{DateTime.Now:yyyyMMddHHmmss}";
                var paymentMethod = "Cash";

                // Save order to database
                var saveResult = await SaveOrderToDatabase(orderNumber, subtotal, tax, total, paymentMethod, customerName, orderTypeForDb);
                
                if (!saveResult.Success)
                {
                    MessageBox.Show($"Warning: Order placed but not saved to database.\n{saveResult.Message}", 
                        "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                // Create receipt data
                var receiptData = new ReceiptData
                {
                    ReceiptNumber = orderNumber,
                    Date = DateTime.Now,
                    Cashier = "Customer Service",
                    OrderType = orderTypeForReceipt,
                    Items = cartItems.Select(c => new Shared.ReceiptItem
                    {
                        Name = c.Name,
                        Quantity = c.Quantity,
                        Price = c.Price
                    }).ToList(),
                    Subtotal = subtotal,
                    Tax = tax,
                    Total = total,
                    PaymentMethod = paymentMethod,
                    AmountPaid = total,
                    Change = 0
                };

                // Show receipt dialog
                var receiptDialog = new ReceiptDialog(receiptData);
                receiptDialog.ShowDialog();

                // Clear cart
                cartItems.Clear();
                UpdateCartSummary();
            }
        }

        private async Task<(bool Success, string Message)> SaveOrderToDatabase(string orderNumber, decimal subtotal, decimal tax, decimal total, string paymentMethod, string customerName, string orderType)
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
                    paymentMethod.ToLower(),
                    AuthenticationService.CurrentUser?.UserId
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

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }

    public class MenuItem
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Icon { get; set; }
        public string Category { get; set; }
        public byte[]? ImageData { get; set; }
    }

    public class CartItem : System.ComponentModel.INotifyPropertyChanged
    {
        private int quantity;
        public string Name { get; set; }
        public decimal Price { get; set; }
        
        public int Quantity
        {
            get => quantity;
            set
            {
                quantity = value;
                OnPropertyChanged(nameof(Quantity));
                OnPropertyChanged(nameof(Total));
            }
        }

        public decimal Total => Price * Quantity;

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }

    // Payment Dialog
    public class PaymentDialog : Window
    {
        private System.Windows.Controls.ComboBox paymentMethodCombo;
        private System.Windows.Controls.TextBox amountTextBox;
        private System.Windows.Controls.TextBlock totalLabel;
        private System.Windows.Controls.TextBlock changeLabel;
        private decimal totalAmount;

        public decimal AmountPaid { get; private set; }
        public string PaymentMethod { get; private set; } = "Cash";

        public PaymentDialog(decimal total)
        {
            totalAmount = total;
            Title = "Payment";
            Width = 500;
            Height = 480;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ResizeMode = ResizeMode.NoResize;

            var grid = new System.Windows.Controls.Grid();
            grid.Margin = new Thickness(40);

            var stackPanel = new System.Windows.Controls.StackPanel();

            // Title
            var titleBlock = new System.Windows.Controls.TextBlock
            {
                Text = "💳 Payment Details",
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Total
            totalLabel = new System.Windows.Controls.TextBlock
            {
                Text = $"Total Amount: ₱{total:F2}",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(220, 38, 38)),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Payment Method
            var methodLabel = new System.Windows.Controls.TextBlock
            {
                Text = "Payment Method:",
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 8)
            };

            paymentMethodCombo = new System.Windows.Controls.ComboBox
            {
                FontSize = 14,
                Padding = new Thickness(12, 10, 12, 10),
                Margin = new Thickness(0, 0, 0, 25)
            };
            paymentMethodCombo.Items.Add("Cash");
            paymentMethodCombo.Items.Add("Credit Card");
            paymentMethodCombo.Items.Add("Debit Card");
            paymentMethodCombo.Items.Add("GCash");
            paymentMethodCombo.Items.Add("PayMaya");
            paymentMethodCombo.SelectedIndex = 0;

            // Amount Paid
            var amountLabel = new System.Windows.Controls.TextBlock
            {
                Text = "Amount Paid:",
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 8)
            };

            amountTextBox = new System.Windows.Controls.TextBox
            {
                FontSize = 14,
                Padding = new Thickness(12, 10, 12, 10),
                Margin = new Thickness(0, 0, 0, 15)
            };
            amountTextBox.TextChanged += AmountTextBox_TextChanged;

            // Change
            changeLabel = new System.Windows.Controls.TextBlock
            {
                Text = "Change: ₱0.00",
                FontSize = 15,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(22, 163, 74)),
                Margin = new Thickness(0, 0, 0, 25)
            };

            // Buttons
            var buttonPanel = new System.Windows.Controls.StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            var payButton = new System.Windows.Controls.Button
            {
                Content = "✓ Pay",
                Width = 100,
                Height = 40,
                Margin = new Thickness(0, 0, 10, 0),
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Cursor = System.Windows.Input.Cursors.Hand
            };
            payButton.Click += PayButton_Click;

            var cancelButton = new System.Windows.Controls.Button
            {
                Content = "Cancel",
                Width = 100,
                Height = 40,
                FontSize = 14,
                Cursor = System.Windows.Input.Cursors.Hand
            };
            cancelButton.Click += (s, e) =>
            {
                DialogResult = false;
                Close();
            };

            buttonPanel.Children.Add(payButton);
            buttonPanel.Children.Add(cancelButton);

            stackPanel.Children.Add(titleBlock);
            stackPanel.Children.Add(totalLabel);
            stackPanel.Children.Add(methodLabel);
            stackPanel.Children.Add(paymentMethodCombo);
            stackPanel.Children.Add(amountLabel);
            stackPanel.Children.Add(amountTextBox);
            stackPanel.Children.Add(changeLabel);
            stackPanel.Children.Add(buttonPanel);

            grid.Children.Add(stackPanel);
            Content = grid;
        }

        private void AmountTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (decimal.TryParse(amountTextBox.Text, out decimal amount))
            {
                var change = amount - totalAmount;
                changeLabel.Text = $"Change: ₱{Math.Max(0, change):F2}";
            }
            else
            {
                changeLabel.Text = "Change: ₱0.00";
            }
        }

        private void PayButton_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(amountTextBox.Text, out decimal amount))
            {
                MessageBox.Show("Please enter a valid amount.", "Invalid Amount", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (amount < totalAmount)
            {
                MessageBox.Show($"Insufficient amount. Total is ₱{totalAmount:F2}", "Insufficient Payment", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AmountPaid = amount;
            PaymentMethod = paymentMethodCombo.SelectedItem?.ToString() ?? "Cash";
            DialogResult = true;
            Close();
        }
    }
}
