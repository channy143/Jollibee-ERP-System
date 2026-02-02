using System.Windows;
using System.Windows.Controls;

namespace JollibeeERP.Views.Admin
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
        }

        private void ViewOrderDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null)
            {
                var orderId = button.Tag.ToString();
                var dialog = new OrderDetailsDialog(orderId);
                dialog.ShowDialog();
            }
        }

        private void NewOrder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NewOrderDialog();
            if (dialog.ShowDialog() == true)
            {
                MessageBox.Show("Order created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                // Refresh dashboard data
            }
        }

        private void AddInventory_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddInventoryDialog();
            if (dialog.ShowDialog() == true)
            {
                MessageBox.Show("Inventory item added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ReportGeneratorDialog();
            dialog.ShowDialog();
        }

        private void ManageStaff_Click(object sender, RoutedEventArgs e)
        {
            // Navigate to HR Management
            var mainWindow = Window.GetWindow(this) as MainDashboardWindow;
            if (mainWindow != null)
            {
                mainWindow.PageTitleTextBlock.Text = "HR Management";
                mainWindow.PageSubtitleTextBlock.Text = "Manage employees and staff";
                mainWindow.ContentFrame.Navigate(new HRManagementView());
            }
        }

        private void ViewLowStockDetails_Click(object sender, RoutedEventArgs e)
        {
            // Navigate to Inventory Management
            var mainWindow = Window.GetWindow(this) as MainDashboardWindow;
            if (mainWindow != null)
            {
                mainWindow.PageTitleTextBlock.Text = "Inventory Management";
                mainWindow.PageSubtitleTextBlock.Text = "Manage stock and supplies";
                mainWindow.ContentFrame.Navigate(new InventoryManagementView());
            }
        }
    }
}
