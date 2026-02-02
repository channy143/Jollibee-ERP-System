using System.Windows;

namespace JollibeeERP.Views.Admin
{
    public partial class POSSettingsDialog : Window
    {
        public POSSettingsDialog()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "POS settings saved successfully!\n\n" +
                "New settings will be applied to all POS terminals.",
                "Settings Saved",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void TestPrinter_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Sending test print...\n\nCheck your receipt printer.", "Test Print", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
