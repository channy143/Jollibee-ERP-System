using System;
using System.Collections.ObjectModel;
using System.Windows;
using JollibeeERP.Models;

namespace JollibeeERP.Views.Admin
{
    public partial class PayrollDetailsDialog : Window
    {
        public PayrollDetailsDialog(Payroll record)
        {
            InitializeComponent();
            LoadDetails(record);
        }

        private void LoadDetails(Payroll record)
        {
            PayrollIdText.Text = record.PayrollId.ToString();
            PeriodText.Text = record.Period;
            ProcessedDateText.Text = record.ProcessedDate.ToString("MMMM dd, yyyy");
            ProcessedByText.Text = record.ProcessedBy;
            TotalAmountText.Text = $"₱{record.TotalAmount:N2}";

            // Sample employee breakdown
            var employees = new ObservableCollection<PayrollEmployeeDetail>
            {
                new PayrollEmployeeDetail { Name = "Juan Dela Cruz", Position = "Manager", GrossPay = 35000m, Deductions = 5250m, NetPay = 29750m },
                new PayrollEmployeeDetail { Name = "Maria Santos", Position = "Cashier", GrossPay = 18000m, Deductions = 2700m, NetPay = 15300m },
                new PayrollEmployeeDetail { Name = "Pedro Garcia", Position = "Cook", GrossPay = 20000m, Deductions = 3000m, NetPay = 17000m },
            };

            EmployeeGrid.ItemsSource = employees;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class PayrollEmployeeDetail
    {
        public string Name { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public decimal GrossPay { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetPay { get; set; }
    }
}
