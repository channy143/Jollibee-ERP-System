using System.Windows;

namespace JollibeeERP.Views.Admin
{
    public partial class PayrollSettingsDialog : Window
    {
        public PayrollSettingsDialog()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Validate inputs
            if (!ValidateSettings())
                return;

            MessageBox.Show(
                "Payroll settings saved successfully!\n\n" +
                "New settings will be applied to future payroll processing.",
                "Settings Saved",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Reset all settings to default values?",
                "Reset Settings",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                TaxRateTextBox.Text = "15";
                SSSRateTextBox.Text = "4.5";
                PhilHealthRateTextBox.Text = "2.5";
                PagIbigRateTextBox.Text = "2";
                OTRateTextBox.Text = "1.25";
                HolidayOTRateTextBox.Text = "2.0";
                NightDiffTextBox.Text = "10";
                WorkingDaysTextBox.Text = "22";
                WorkingHoursTextBox.Text = "8";
                PayFrequencyComboBox.SelectedIndex = 0;

                MessageBox.Show("Settings reset to default values.", "Reset Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateSettings()
        {
            if (!decimal.TryParse(TaxRateTextBox.Text, out decimal taxRate) || taxRate < 0 || taxRate > 100)
            {
                MessageBox.Show("Please enter a valid tax rate (0-100).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(OTRateTextBox.Text, out decimal otRate) || otRate < 1)
            {
                MessageBox.Show("Please enter a valid overtime rate (minimum 1.0).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(WorkingDaysTextBox.Text, out int workingDays) || workingDays < 1 || workingDays > 31)
            {
                MessageBox.Show("Please enter valid working days (1-31).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }
    }
}
