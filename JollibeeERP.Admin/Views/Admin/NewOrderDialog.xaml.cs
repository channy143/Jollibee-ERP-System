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
    public partial class NewOrderDialog : Window
    {
        private ObservableCollection<MenuItemWrapper> menuItems;
        private readonly OrderService _orderService;
        private readonly InventoryService _inventoryService;

        public NewOrderDialog()
        {
            InitializeComponent();
            _orderService = ServiceProvider.GetOrderService();
            _inventoryService = ServiceProvider.GetInventoryService();
            Loaded += NewOrderDialog_Loaded;
        }

        private async void NewOrderDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadMenuItemsAsync();
        }

        private async Task LoadMenuItemsAsync()
        {
            try
            {
                var items = await _inventoryService.GetAllMenuItemsAsync();
                menuItems = new ObservableCollection<MenuItemWrapper>(
                    items.Select(item => new MenuItemWrapper(item))
                );

                MenuItemsControl.ItemsSource = menuItems;
                UpdateTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading menu items: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is MenuItemWrapper item)
            {
                item.Quantity++;
                UpdateTotals();
            }
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is MenuItemWrapper item)
            {
                if (item.Quantity > 0)
                {
                    item.Quantity--;
                    UpdateTotals();
                }
            }
        }

        private void UpdateTotals()
        {
            var subtotal = menuItems.Sum(item => item.Total);
            var tax = subtotal * 0.12m;
            var total = subtotal + tax;

            SubtotalText.Text = $"₱{subtotal:F2}";
            TaxText.Text = $"₱{tax:F2}";
            TotalText.Text = $"₱{total:F2}";
        }

        private async void CreateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CustomerNameTextBox.Text))
            {
                MessageBox.Show("Please enter customer name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var itemsOrdered = menuItems.Where(item => item.Quantity > 0).ToList();
            if (itemsOrdered.Count == 0)
            {
                MessageBox.Show("Please select at least one item.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var orderType = (OrderTypeComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Dine-In";
            var paymentMethod = "Cash"; // Default payment method

            try
            {
                // Create list of items with quantities
                var orderItems = new List<(Models.MenuItem Item, int Quantity)>();
                foreach (var item in itemsOrdered)
                {
                    orderItems.Add((item.MenuItem, item.Quantity));
                }

                // Create order in database
                var result = await _orderService.CreateOrderAsync(
                    orderItems,
                    CustomerNameTextBox.Text,
                    orderType,
                    paymentMethod
                );

                if (result.Success)
                {
                    MessageBox.Show(
                        $"Order Created Successfully!\n\n" +
                        $"Order #: {result.Order?.OrderNumber}\n" +
                        $"Customer: {CustomerNameTextBox.Text}\n" +
                        $"Type: {orderType}\n" +
                        $"Items: {itemsOrdered.Count}\n" +
                        $"Total: ₱{result.Order?.Total:F2}",
                        "Order Created",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show(
                        $"Failed to create order:\n{result.Message}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error creating order: {ex.Message}",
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

    public class MenuItemWrapper : System.ComponentModel.INotifyPropertyChanged
    {
        private int quantity;
        public Models.MenuItem MenuItem { get; }

        public MenuItemWrapper(Models.MenuItem menuItem)
        {
            MenuItem = menuItem;
        }

        public string Name => MenuItem.Name;
        public decimal Price => MenuItem.Price;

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
