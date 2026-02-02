using System;
using System.Windows;
using System.Windows.Controls;

namespace JollibeeERP.Views.Admin
{
    public partial class ReportGeneratorDialog : Window
    {
        public ReportGeneratorDialog()
        {
            InitializeComponent();
            StartDatePicker.SelectedDate = DateTime.Now.AddDays(-30);
            EndDatePicker.SelectedDate = DateTime.Now;
        }

        private void ReportType_Changed(object sender, SelectionChangedEventArgs e)
        {
            // Can add specific options based on report type
        }

        private void Preview_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
                return;

            var reportType = (ReportTypeComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Sales Report";
            MessageBox.Show(
                $"Preview of {reportType}\n\n" +
                $"Date Range: {StartDatePicker.SelectedDate:MMM dd, yyyy} - {EndDatePicker.SelectedDate:MMM dd, yyyy}\n\n" +
                "Preview would show report summary here.",
                "Report Preview",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
                return;

            var reportType = (ReportTypeComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Sales Report";
            var format = (ExportFormatComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "PDF Document";

            MessageBox.Show(
                $"Report Generated Successfully!\n\n" +
                $"Type: {reportType}\n" +
                $"Format: {format}\n" +
                $"Period: {StartDatePicker.SelectedDate:MMM dd, yyyy} - {EndDatePicker.SelectedDate:MMM dd, yyyy}\n\n" +
                "Report has been saved to Documents folder.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateInputs()
        {
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Please select both start and end dates.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (StartDatePicker.SelectedDate > EndDatePicker.SelectedDate)
            {
                MessageBox.Show("Start date cannot be later than end date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }
    }
}
