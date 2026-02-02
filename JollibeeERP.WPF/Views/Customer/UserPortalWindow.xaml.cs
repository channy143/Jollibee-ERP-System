using System;
using System.Windows;
using System.Windows.Input;

namespace JollibeeERP.Views.Customer
{
    public partial class UserPortalWindow : Window
    {
        public UserPortalWindow()
        {
            InitializeComponent();
        }

        private void NavigateToHome(object sender, RoutedEventArgs e)
        {
            // Home is always visible in simplified version
        }

        private void NavigateToOrder(object sender, RoutedEventArgs e)
        {
            var orderWindow = new OrderWindow();
            orderWindow.Show();
            this.Close();
        }

        private void NavigateToOrder(object sender, MouseButtonEventArgs e)
        {
            NavigateToOrder(sender, new RoutedEventArgs());
        }

        private void NavigateToKiosk(object sender, RoutedEventArgs e)
        {
            var kioskWindow = new KioskWindow();
            kioskWindow.Show();
            this.Close();
        }

        private void NavigateToKiosk(object sender, MouseButtonEventArgs e)
        {
            NavigateToKiosk(sender, new RoutedEventArgs());
        }

        private void NavigateToFeedback(object sender, RoutedEventArgs e)
        {
            var feedbackWindow = new FeedbackWindow();
            feedbackWindow.Show();
            this.Close();
        }

        private void NavigateToFeedback(object sender, MouseButtonEventArgs e)
        {
            NavigateToFeedback(sender, new RoutedEventArgs());
        }

        private void NavigateToRewards(object sender, RoutedEventArgs e)
        {
            var rewardsWindow = new RewardsWindow();
            rewardsWindow.Show();
            this.Close();
        }

        private void NavigateToRewards(object sender, MouseButtonEventArgs e)
        {
            NavigateToRewards(sender, new RoutedEventArgs());
        }

        private void NavigateToPromotions(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show(
                "Current Promotions\n\n🎉 Buy 1 Take 1 Chickenjoy\n🎉 Family Meal Deal - Save 20%\n🎉 Free Sundae with Yumburger Meal\n🎉 Student Discount - 15% off\n🎉 Birthday Promo - Free Cake\n\nValid until end of month!",
                "🎉 Promotions & Deals",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void NavigateToAbout(object sender, MouseButtonEventArgs e)
        {
            var aboutDialog = new AboutJollibeeDialog
            {
                Owner = this
            };

            aboutDialog.ShowDialog();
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
