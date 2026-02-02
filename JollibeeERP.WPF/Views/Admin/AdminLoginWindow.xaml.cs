using System.Windows;
using JollibeeERP.Services;
using JollibeeERP.Views.Staff;

namespace JollibeeERP.Views.Admin
{
    public partial class AdminLoginWindow : Window
    {
        private readonly AuthenticationService _authService;

        public AdminLoginWindow()
        {
            InitializeComponent();
            _authService = new AuthenticationService(new DatabaseContext());
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorMessageTextBlock.Visibility = Visibility.Collapsed;

            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter both username and password.");
                return;
            }

            // Disable button during login
            var button = sender as System.Windows.Controls.Button;
            if (button != null)
            {
                button.IsEnabled = false;
                button.Content = "Logging in...";
            }

            var (success, message, user) = await _authService.LoginAsync(username, password);

            if (button != null)
            {
                button.IsEnabled = true;
                button.Content = "LOGIN";
            }

            if (success && user != null)
            {
                // CRITICAL: Reject customer role
                if (user.Role.ToLower() == "customer")
                {
                    _authService.Logout();
                    ShowError("Customer accounts are not permitted to access the admin portal. Please use the customer portal instead.");
                    return;
                }

                // Role-based navigation routing
                string role = user.Role.ToLower();
                
                if (role == "staff")
                {
                    // Route staff to Staff Dashboard
                    var staffDashboard = new StaffDashboardWindow();
                    staffDashboard.Show();
                    this.Close();
                }
                else if (role == "admin" || role == "manager")
                {
                    // Route admin and manager to Main Dashboard
                    var mainWindow = new MainDashboardWindow();
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    ShowError("Invalid role. Access denied.");
                }
            }
            else
            {
                ShowError(message);
            }
        }

        private void ShowError(string message)
        {
            ErrorMessageTextBlock.Text = message;
            ErrorMessageTextBlock.Visibility = Visibility.Visible;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var startupWindow = new StartupWindow();
            startupWindow.Show();
            this.Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
