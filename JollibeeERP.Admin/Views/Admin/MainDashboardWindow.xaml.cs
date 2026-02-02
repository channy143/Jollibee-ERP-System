using System.Windows;
using System.Windows.Controls;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class MainDashboardWindow : Window
    {
        public MainDashboardWindow()
        {
            InitializeComponent();
            LoadUserInfo();
            ConfigureMenuByRole();
            NavigateToDashboard(null, null);
        }

        private void LoadUserInfo()
        {
            var currentUser = AuthenticationService.CurrentUser;
            if (currentUser != null)
            {
                UserNameTextBlock.Text = currentUser.FullName;
                UserRoleTextBlock.Text = char.ToUpper(currentUser.Role[0]) + currentUser.Role.Substring(1);
            }
        }

        private void ConfigureMenuByRole()
        {
            var currentUser = AuthenticationService.CurrentUser;
            if (currentUser == null) return;

            string role = currentUser.Role.ToLower();

            // Manager has limited access compared to admin
            if (role == "manager")
            {
                // Managers can't access:
                // - Payroll (sensitive financial data)
                // - Some admin-only features
                if (PayrollButton != null)
                    PayrollButton.Visibility = Visibility.Collapsed;
            }

            // Note: Staff users should never reach this window
            // They are routed to StaffDashboardWindow in AdminLoginWindow
            if (role == "staff")
            {
                MessageBox.Show(
                    "Staff members should use the Staff Dashboard.\nRedirecting...",
                    "Access Notice",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                
                var staffDashboard = new Staff.StaffDashboardWindow();
                staffDashboard.Show();
                this.Close();
            }
        }

        private void NavigateToDashboard(object? sender, RoutedEventArgs? e)
        {
            PageTitleTextBlock.Text = "Dashboard";
            PageSubtitleTextBlock.Text = "Overview of your restaurant operations";
            ContentFrame.Navigate(new DashboardView());
        }

        private void NavigateToOrders(object sender, RoutedEventArgs e)
        {
            PageTitleTextBlock.Text = "Order Management";
            PageSubtitleTextBlock.Text = "Manage and track customer orders";
            ContentFrame.Navigate(new OrderManagementView());
        }

        private void NavigateToInventory(object sender, RoutedEventArgs e)
        {
            PageTitleTextBlock.Text = "Inventory Management";
            PageSubtitleTextBlock.Text = "Manage ingredients, recipes, and menu items";
            ContentFrame.Navigate(new InventoryManagementView());
        }

        private void NavigateToSales(object sender, RoutedEventArgs e)
        {
            PageTitleTextBlock.Text = "Sales & Reports";
            PageSubtitleTextBlock.Text = "View sales analytics and generate reports";
            ContentFrame.Navigate(new SalesReportsView());
        }

        private void NavigateToHR(object sender, RoutedEventArgs e)
        {
            PageTitleTextBlock.Text = "Human Resources";
            PageSubtitleTextBlock.Text = "Manage employees, attendance, and schedules";
            ContentFrame.Navigate(new HumanResourcesView());
        }

        private void NavigateToPayroll(object sender, RoutedEventArgs e)
        {
            PageTitleTextBlock.Text = "Payroll System";
            PageSubtitleTextBlock.Text = "Process employee salaries and benefits";
            ContentFrame.Navigate(new PayrollView());
        }

        private void NavigateToCustomer(object sender, RoutedEventArgs e)
        {
            PageTitleTextBlock.Text = "Customer Engagement";
            PageSubtitleTextBlock.Text = "Manage feedback, loyalty programs, and promotions";
            ContentFrame.Navigate(new CustomerEngagementView());
        }

        private void NavigateToPOS(object sender, RoutedEventArgs e)
        {
            PageTitleTextBlock.Text = "POS System";
            PageSubtitleTextBlock.Text = "Point of Sale for order processing";
            ContentFrame.Navigate(new POSSystemView());
        }

        private void NavigateToKiosk(object sender, RoutedEventArgs e)
        {
            PageTitleTextBlock.Text = "Admin Kiosk Manager";
            PageSubtitleTextBlock.Text = "Manage and monitor kiosk systems";
            var kioskWindow = new AdminKioskWindow();
            kioskWindow.Show();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                AuthenticationService.LogoutStatic();

                var loginWindow = new AdminLoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}
