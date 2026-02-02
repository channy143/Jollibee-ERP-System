using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using JollibeeERP.Models;
using JollibeeERP.Services;
using JollibeeERP.Views.Shared;

namespace JollibeeERP.Views.Admin
{
    public partial class POSSystemView : Page
    {
        private readonly InventoryService _inventoryService;
        private readonly OrderService _orderService;
        private readonly KioskService _kioskService;

        private ObservableCollection<MenuItem> menuItems;
        private ObservableCollection<CartItem> cartItems;

        public POSSystemView()
        {
            InitializeComponent();

            _inventoryService = ServiceProvider.GetInventoryService();
            _orderService = ServiceProvider.GetOrderService();
            _kioskService = ServiceProvider.GetKioskService();

            menuItems = new ObservableCollection<MenuItem>();
            cartItems = new ObservableCollection<CartItem>();

            CartItemsControl.ItemsSource = cartItems;

            Loaded += POSSystemView_Loaded;
        }

        private async void POSSystemView_Loaded(object sender, RoutedEventArgs e)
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
                        Category = item.Category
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
            if (sender is Button button && button.Tag is string category)
            {
                LoadCategory(category);
            }
        }

        private void MenuItem_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is not Border border || border.DataContext is not MenuItem menuItem)
                return;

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
            if (sender is not Button button || button.Tag is not CartItem cartItem)
                return;

            cartItem.Quantity++;
            UpdateCartSummary();
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not CartItem cartItem)
                return;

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
            if (sender is not Button button || button.Tag is not CartItem cartItem)
                return;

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
                MessageBox.Show("Your cart is empty! Please add items to the order.",
                    "Empty Cart", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var customerNameInput = CustomerNameTextBox.Text;
            var customerName = string.IsNullOrWhiteSpace(customerNameInput)
                ? "Walk-in"
                : customerNameInput.Trim();

            var selectedOrderTypeItem = OrderTypeComboBox.SelectedItem as ComboBoxItem;
            var selectedOrderTypeText = selectedOrderTypeItem?.Content?.ToString() ?? "Dine In";
            var orderTypeForDb = selectedOrderTypeText == "Take Out" ? "takeout" : "dine_in";
            var orderTypeForReceipt = selectedOrderTypeText;

            var subtotal = cartItems.Sum(c => c.Total);
            var tax = subtotal * 0.12m;
            var total = subtotal + tax;
            var orderSummary = string.Join("\n", cartItems.Select(c => $"• {c.Name} x{c.Quantity} - ₱{c.Total:F2}"));

            var result = MessageBox.Show(
                $"Order Summary:\n\n{orderSummary}\n\nTotal: ₱{total:F2}\n\nConfirm this POS order?",
                "Confirm Order",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            var orderNumber = $"POS{DateTime.Now:yyyyMMddHHmmss}";
            var paymentMethodDisplay = "Cash";
            var paymentMethodForDb = paymentMethodDisplay.ToLower();

            var (success, message, order) = await SaveOrderToDatabase(orderNumber, subtotal, tax, total, paymentMethodForDb, customerName, orderTypeForDb);

            if (!success)
            {
                MessageBox.Show($"Warning: Order placed but not saved to database.\n{message}",
                    "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            if (success && order != null)
            {
                await RecordTransactionAsync(order);
            }

            var currentUser = AuthenticationService.CurrentUser;

            var receiptData = new ReceiptData
            {
                ReceiptNumber = orderNumber,
                Date = DateTime.Now,
                Cashier = currentUser?.Username ?? "Admin",
                OrderType = orderTypeForReceipt,
                CustomerName = customerName,
                Items = cartItems.Select(c => new ReceiptItem
                {
                    Name = c.Name,
                    Quantity = c.Quantity,
                    Price = c.Price
                }).ToList(),
                Subtotal = subtotal,
                Tax = tax,
                Total = total,
                PaymentMethod = paymentMethodDisplay,
                AmountPaid = total,
                Change = 0
            };

            var receiptDialog = new ReceiptDialog(receiptData);
            receiptDialog.ShowDialog();

            cartItems.Clear();
            UpdateCartSummary();
        }

        private async Task<(bool Success, string Message, Order? Order)> SaveOrderToDatabase(string orderNumber, decimal subtotal, decimal tax, decimal total, string paymentMethod, string customerName, string orderType)
        {
            try
            {
                var dbMenuItems = await _inventoryService.GetAllMenuItemsAsync();

                var orderItems = new List<(Models.MenuItem Item, int Quantity)>();
                foreach (var cartItem in cartItems)
                {
                    var dbMenuItem = dbMenuItems.FirstOrDefault(m => m.Name == cartItem.Name);
                    if (dbMenuItem != null)
                    {
                        orderItems.Add((dbMenuItem, cartItem.Quantity));
                    }
                }

                if (orderItems.Count == 0)
                {
                    return (false, "No valid menu items found in cart.", null);
                }

                var result = await _orderService.CreateOrderAsync(
                    orderItems,
                    customerName,
                    orderType,
                    paymentMethod,
                    AuthenticationService.CurrentUser?.UserId
                );

                return (result.Success, result.Message, result.Order);
            }
            catch (Exception ex)
            {
                return (false, $"Error saving order: {ex.Message}", null);
            }
        }

        private async Task RecordTransactionAsync(Order order)
        {
            try
            {
                var currentUser = AuthenticationService.CurrentUser;

                var transaction = new Transaction
                {
                    TransactionNumber = order.OrderNumber,
                    OrderId = order.OrderId,
                    KioskId = null,
                    Terminal = "Admin POS",
                    Cashier = currentUser?.Username ?? "Admin",
                    PaymentMethod = order.PaymentMethod,
                    Amount = order.Total,
                    AmountTendered = order.Total,
                    ChangeAmount = 0,
                    Status = "completed"
                };

                await _kioskService.RecordTransactionAsync(transaction);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error recording POS transaction: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ViewTransactions_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new POSTransactionsDialog();
            dialog.ShowDialog();
        }

        private void POSSettings_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new POSSettingsDialog();
            dialog.ShowDialog();
        }
    }

    public class MenuItem
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Icon { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
    }

    public class CartItem : System.ComponentModel.INotifyPropertyChanged
    {
        private int quantity;

        public string Name { get; set; } = string.Empty;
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

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}
