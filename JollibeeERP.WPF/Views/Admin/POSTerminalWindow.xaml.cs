using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using JollibeeERP.Services;
using JollibeeERP.Views.Shared;

namespace JollibeeERP.Views.Admin
{
    public partial class POSTerminalWindow : Window
    {
        private readonly InventoryService _inventoryService;
        private readonly OrderService _orderService;
        private ObservableCollection<POSMenuItem> allMenuItems;
        private ObservableCollection<POSOrderItem> orderItems;
        private DispatcherTimer timer;
        private int orderCounter = 1;

        public POSTerminalWindow()
        {
            InitializeComponent();
            _inventoryService = ServiceProvider.GetInventoryService();
            _orderService = ServiceProvider.GetOrderService();
            allMenuItems = new ObservableCollection<POSMenuItem>();
            orderItems = new ObservableCollection<POSOrderItem>();
            OrderItemsControl.ItemsSource = orderItems;
            UpdateOrderNumber();
            StartClock();
            Loaded += POSTerminalWindow_Loaded;
        }

        private async void POSTerminalWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadMenuItemsAsync();
        }

        private void StartClock()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => ClockText.Text = DateTime.Now.ToString("h:mm:ss tt");
            timer.Start();
            ClockText.Text = DateTime.Now.ToString("h:mm:ss tt");
        }

        private async Task LoadMenuItemsAsync()
        {
            try
            {
                var menuItems = await _inventoryService.GetAllMenuItemsAsync();
                allMenuItems.Clear();
                
                foreach (var item in menuItems.Where(m => m.Available))
                {
                    allMenuItems.Add(new POSMenuItem
                    {
                        Name = item.Name,
                        Price = item.Price,
                        Icon = GetCategoryIcon(item.Category),
                        Category = item.Category,
                        ImageData = item.ImageData
                    });
                }

                MenuItemsControl.ItemsSource = allMenuItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading menu items: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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

        private void Category_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string category)
            {
                if (category == "All")
                {
                    MenuItemsControl.ItemsSource = allMenuItems;
                }
                else
                {
                    var filtered = allMenuItems.Where(item => item.Category == category).ToList();
                    MenuItemsControl.ItemsSource = new ObservableCollection<POSMenuItem>(filtered);
                }
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is POSMenuItem menuItem)
            {
                var existingItem = orderItems.FirstOrDefault(i => i.Name == menuItem.Name);
                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    orderItems.Add(new POSOrderItem
                    {
                        Name = menuItem.Name,
                        Price = menuItem.Price,
                        Quantity = 1
                    });
                }
                UpdateTotals();
            }
        }

        private void IncreaseQty_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is POSOrderItem item)
            {
                item.Quantity++;
                UpdateTotals();
            }
        }

        private void DecreaseQty_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is POSOrderItem item)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                    UpdateTotals();
                }
            }
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is POSOrderItem item)
            {
                orderItems.Remove(item);
                UpdateTotals();
            }
        }

        private void UpdateTotals()
        {
            var subtotal = orderItems.Sum(item => item.Total);
            var tax = subtotal * 0.12m;
            var total = subtotal + tax;

            SubtotalText.Text = $"₱{subtotal:F2}";
            TaxText.Text = $"₱{tax:F2}";
            TotalText.Text = $"₱{total:F2}";
        }

        private void UpdateOrderNumber()
        {
            OrderNumberText.Text = $"Order #{orderCounter:D3} - {DateTime.Now:MMM dd, yyyy}";
        }

        private async void PayNow_Click(object sender, RoutedEventArgs e)
        {
            if (orderItems.Count == 0)
            {
                MessageBox.Show("Please add items to the order.", "Empty Order", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Process payment?\n\nTotal Amount: {TotalText.Text}\n\nPayment Method: Cash",
                "Confirm Payment",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Get menu items from database to create order
                    var allMenuItems = await _inventoryService.GetAllMenuItemsAsync();
                    var orderItemsList = new List<(JollibeeERP.Models.MenuItem Item, int Quantity)>();

                    foreach (var posItem in orderItems)
                    {
                        var menuItem = allMenuItems.FirstOrDefault(m => m.Name == posItem.Name);
                        if (menuItem != null)
                        {
                            orderItemsList.Add((menuItem, posItem.Quantity));
                        }
                    }

                    // Get current user ID
                    var currentUser = AuthenticationService.CurrentUser;
                    int? createdBy = currentUser?.UserId;

                    // Create order in database
                    var (success, message, order) = await _orderService.CreateOrderAsync(
                        orderItemsList,
                        "Walk-in",
                        "dine_in",
                        "cash",
                        createdBy
                    );

                    if (success && order != null)
                    {
                        // Calculate values
                        var subtotal = orderItems.Sum(item => item.Total);
                        var tax = subtotal * 0.12m;
                        var total = subtotal + tax;

                        // Create receipt data
                        var receiptData = new ReceiptData
                        {
                            ReceiptNumber = order.OrderNumber,
                            Date = DateTime.Now,
                            Cashier = currentUser?.Username ?? "Admin",
                            OrderType = "Dine In",
                            Items = orderItems.Select(item => new ReceiptItem
                            {
                                Name = item.Name,
                                Quantity = item.Quantity,
                                Price = item.Price
                            }).ToList(),
                            Subtotal = subtotal,
                            Tax = tax,
                            Total = total,
                            PaymentMethod = "Cash",
                            AmountPaid = total,
                            Change = 0
                        };

                        // Show receipt dialog
                        var receiptDialog = new ReceiptDialog(receiptData);
                        receiptDialog.ShowDialog();

                        ClearOrder();
                        orderCounter++;
                        UpdateOrderNumber();
                    }
                    else
                    {
                        MessageBox.Show(
                            $"Order creation failed:\n{message}",
                            "Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error processing payment:\n{ex.Message}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        private void ClearOrder_Click(object sender, RoutedEventArgs e)
        {
            if (orderItems.Count > 0)
            {
                var result = MessageBox.Show("Clear all items from the order?", "Clear Order", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    ClearOrder();
                }
            }
        }

        private void ClearOrder()
        {
            orderItems.Clear();
            UpdateTotals();
        }

        private void HoldOrder_Click(object sender, RoutedEventArgs e)
        {
            if (orderItems.Count > 0)
            {
                MessageBox.Show("Order has been placed on hold.", "Hold Order", MessageBoxButton.OK, MessageBoxImage.Information);
                ClearOrder();
            }
        }
    }

    public class POSMenuItem
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Icon { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public byte[]? ImageData { get; set; }
    }

    public class POSOrderItem : System.ComponentModel.INotifyPropertyChanged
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
