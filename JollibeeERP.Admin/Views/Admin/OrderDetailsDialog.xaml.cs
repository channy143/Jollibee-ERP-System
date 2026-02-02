using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class OrderDetailsDialog : Window
    {
        private readonly OrderService _orderService;

        public OrderDetailsDialog(string? orderId)
        {
            InitializeComponent();
            _orderService = ServiceProvider.GetOrderService();
            Loaded += async (s, e) => await LoadOrderDetailsAsync(orderId ?? "001");
        }

        private async Task LoadOrderDetailsAsync(string orderNumber)
        {
            try
            {
                var orderService = ServiceProvider.GetOrderService();
                var order = await orderService.GetOrderByNumberAsync(orderNumber);
                
                if (order == null)
                {
                    MessageBox.Show($"Order {orderNumber} not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                // Display order information
                OrderNumberText.Text = $"Order #{order.OrderNumber}";
                OrderDateText.Text = order.OrderDate.ToString("MMMM dd, yyyy - h:mm tt");
                CustomerNameText.Text = order.CustomerName ?? "Walk-in Customer";
                CustomerContactText.Text = "N/A"; // Contact not stored in Order model
                OrderTypeText.Text = order.OrderType ?? "Dine-In";

                // Load order items
                var items = new ObservableCollection<OrderItemDetail>();
                foreach (var item in order.OrderItems)
                {
                    items.Add(new OrderItemDetail
                    {
                        ItemName = item.MenuItem?.Name ?? "Unknown Item",
                        Quantity = item.Quantity,
                        Price = item.UnitPrice
                    });
                }

                OrderItemsGrid.ItemsSource = items;

                // Calculate totals
                SubtotalText.Text = $"₱{order.Subtotal:F2}";
                TaxText.Text = $"₱{order.Tax:F2}";
                TotalText.Text = $"₱{order.Total:F2}";

                StatusText.Text = order.Status;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading order details: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PrintReceipt_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Receipt would be sent to printer.", "Print Receipt", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class OrderItemDetail
    {
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total => Quantity * Price;
    }
}
