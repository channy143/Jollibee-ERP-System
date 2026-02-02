using System.Windows;

namespace JollibeeERP.Views.Admin
{
    public partial class KioskNotificationDialog : Window
    {
        public KioskNotificationDialog()
        {
            InitializeComponent();
        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MessageTextBox.Text))
            {
                MessageBox.Show("Please enter a message.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show(
                "Notification sent to all kiosks!\n\n" +
                "The message will be displayed on all active kiosk screens.",
                "Notification Sent",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
