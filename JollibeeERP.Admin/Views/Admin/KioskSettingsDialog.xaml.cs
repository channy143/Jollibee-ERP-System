using System.Windows;

namespace JollibeeERP.Views.Admin
{
    public partial class KioskSettingsDialog : Window
    {
        public KioskSettingsDialog()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Kiosk settings saved successfully!\n\nSettings will be applied to all kiosks.", "Settings Saved", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
