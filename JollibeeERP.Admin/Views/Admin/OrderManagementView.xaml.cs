using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class OrderManagementView : Page
    {
        private readonly OrderService _orderService;
        private ObservableCollection<Order> allOrders;
        private ObservableCollection<Order> filteredOrders;

        public OrderManagementView()
        {
            InitializeComponent();
            _orderService = ServiceProvider.GetOrderService();
            allOrders = new ObservableCollection<Order>();
            filteredOrders = new ObservableCollection<Order>();
            OrdersDataGrid.ItemsSource = filteredOrders;
            Loaded += OrderManagementView_Loaded;
            StatusFilterComboBox.SelectedIndex = 0;
        }

        private async void OrderManagementView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                var orders = await _orderService.GetOrdersAsync();
                allOrders.Clear();
                foreach (var order in orders)
                {
                    allOrders.Add(order);
                }

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void StatusFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (allOrders == null) return;

            var searchText = SearchTextBox?.Text?.ToLower() ?? "";
            var selectedStatus = (StatusFilterComboBox?.SelectedItem as ComboBoxItem)?.Content?.ToString();

            var filtered = allOrders.Where(order =>
            {
                bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                                   order.OrderNumber.ToLower().Contains(searchText) ||
                                   order.CustomerName.ToLower().Contains(searchText);

                bool matchesStatus = selectedStatus == "All Orders" ||
                                   string.IsNullOrEmpty(selectedStatus) ||
                                   order.Status == selectedStatus;

                return matchesSearch && matchesStatus;
            }).ToList();

            filteredOrders.Clear();
            foreach (var order in filtered)
            {
                filteredOrders.Add(order);
            }
        }

        private async void NewOrder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NewOrderDialog();
            if (dialog.ShowDialog() == true)
            {
                // Refresh the orders list
                await LoadOrdersAsync();
                MessageBox.Show("Order has been added to the system.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void OrdersDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is Order order)
            {
                ViewOrderDetails(order);
            }
        }

        private void ViewOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Order order)
            {
                ViewOrderDetails(order);
            }
        }

        private void ViewOrderDetails(Order order)
        {
            var dialog = new OrderDetailsDialog(order.OrderNumber);
            dialog.ShowDialog();
        }

        private void EditOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Order order)
            {
                MessageBox.Show($"Edit Order: {order.OrderNumber}\n\nThis would open an edit form.", "Edit Order", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void PrepareOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Order order)
            {
                if (order.Status == "pending")
                {
                    var success = await _orderService.UpdateOrderStatusAsync(order.OrderId, "preparing");
                    if (success)
                    {
                        await LoadOrdersAsync();
                        MessageBox.Show($"Order {order.OrderNumber} is now being prepared.", "Status Updated", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Only pending orders can be prepared.", "Invalid Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private async void ReadyOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Order order)
            {
                if (order.Status == "preparing")
                {
                    var success = await _orderService.UpdateOrderStatusAsync(order.OrderId, "ready");
                    if (success)
                    {
                        await LoadOrdersAsync();
                        MessageBox.Show($"Order {order.OrderNumber} is ready for pickup/delivery.", "Status Updated", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Only preparing orders can be marked as ready.", "Invalid Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private async void CompleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Order order)
            {
                if (order.Status == "ready")
                {
                    var success = await _orderService.UpdateOrderStatusAsync(order.OrderId, "completed");
                    if (success)
                    {
                        await LoadOrdersAsync();
                        MessageBox.Show($"Order {order.OrderNumber} has been completed!", "Status Updated", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Only ready orders can be completed.", "Invalid Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private async void CancelOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Order order)
            {
                if (order.Status == "completed" || order.Status == "cancelled")
                {
                    MessageBox.Show("Cannot cancel completed or already cancelled orders.", "Invalid Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Are you sure you want to cancel order {order.OrderNumber}?",
                    "Cancel Order",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    var success = await _orderService.UpdateOrderStatusAsync(order.OrderId, "cancelled");
                    if (success)
                    {
                        await LoadOrdersAsync();
                        MessageBox.Show("Order cancelled successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
        }
    }
}
