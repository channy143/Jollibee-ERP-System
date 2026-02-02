using System.Windows;
using System.Windows.Controls;

namespace JollibeeERP.Views.Admin
{
    public partial class PayrollView : Page
    {
        public PayrollView()
        {
            InitializeComponent();
        }

        private void GeneratePayroll_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new PayrollGeneratorDialog();
            dialog.ShowDialog();
        }

        private void ViewHistory_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new PayrollHistoryDialog();
            dialog.ShowDialog();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new PayrollSettingsDialog();
            dialog.ShowDialog();
        }
    }
}
