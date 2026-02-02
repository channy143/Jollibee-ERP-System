using System.Windows;
using System.Windows.Input;
using JollibeeERP.Views.Admin;
using JollibeeERP.Views.Customer;

namespace JollibeeERP.Views
{
    public partial class StartupWindow : Window
    {
        public StartupWindow()
        {
            InitializeComponent();
        }

        private void UserPortal_Click(object sender, RoutedEventArgs e)
        {
            var userPortal = new UserPortalWindow();
            userPortal.Show();
            this.Close();
        }

        private void UserPortal_Click(object sender, MouseButtonEventArgs e)
        {
            var userPortal = new UserPortalWindow();
            userPortal.Show();
            this.Close();
        }

        private void AdminPortal_Click(object sender, RoutedEventArgs e)
        {
            var adminLogin = new AdminLoginWindow();
            adminLogin.Show();
            this.Close();
        }

        private void AdminPortal_Click(object sender, MouseButtonEventArgs e)
        {
            var adminLogin = new AdminLoginWindow();
            adminLogin.Show();
            this.Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
