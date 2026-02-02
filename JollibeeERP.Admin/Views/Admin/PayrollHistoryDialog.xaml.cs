using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class PayrollHistoryDialog : Window
    {
        private readonly PayrollService _payrollService;

        public PayrollHistoryDialog()
        {
            InitializeComponent();
            _payrollService = ServiceProvider.GetPayrollService();
            Loaded += PayrollHistoryDialog_Loaded;
        }

        private async void PayrollHistoryDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadPayrollHistoryAsync();
        }

        private async Task LoadPayrollHistoryAsync()
        {
            try
            {
                var payrolls = await _payrollService.GetAllPayrollsAsync();
                var history = new ObservableCollection<Payroll>(payrolls);
                PayrollHistoryGrid.ItemsSource = history;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading payroll history: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Payroll record)
            {
                var dialog = new PayrollDetailsDialog(record);
                dialog.ShowDialog();
            }
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Payroll record)
            {
                var dialog = new PayrollExportDialog(record);
                dialog.ShowDialog();
            }
        }

        private void ExportAll_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Exporting all payroll records\n\n" +
                "Format: Excel (.xlsx)\n" +
                "Location: Documents/Payroll/PayrollHistory.xlsx",
                "Export All",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
