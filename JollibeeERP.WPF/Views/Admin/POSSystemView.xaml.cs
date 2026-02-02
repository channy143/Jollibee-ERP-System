using System.Windows;
using System.Windows.Controls;

namespace JollibeeERP.Views.Admin
{
    public partial class POSSystemView : Page
    {
        public POSSystemView()
        {
            InitializeComponent();
        }

        private void OpenPOS_Click(object sender, RoutedEventArgs e)
        {
            var posWindow = new POSTerminalWindow();
            posWindow.Show();
        }

        private void ViewTransactions_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new POSTransactionsDialog();
            dialog.ShowDialog();
        }

        private void POSSettings_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new POSSettingsDialog();
            dialog.ShowDialog();
        }
    }
}
