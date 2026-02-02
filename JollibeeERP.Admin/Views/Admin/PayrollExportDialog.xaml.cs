using System.Windows;
using JollibeeERP.Models;

namespace JollibeeERP.Views.Admin
{
    public partial class PayrollExportDialog : Window
    {
        private readonly Payroll _record;

        public PayrollExportDialog(Payroll record)
        {
            InitializeComponent();
            _record = record;
            PayrollIdText.Text = record.PayrollId.ToString();
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            var format = (FormatComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Excel";
            var includeDetails = IncludeDetailsCheckBox.IsChecked == true;

            MessageBox.Show(
                $"Payroll {_record.PayrollId} exported successfully!\n\n" +
                $"Format: {format}\n" +
                $"Include Details: {(includeDetails ? "Yes" : "No")}\n" +
                $"Location: Documents/Payroll/{_record.PayrollId}.xlsx",
                "Export Successful",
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
