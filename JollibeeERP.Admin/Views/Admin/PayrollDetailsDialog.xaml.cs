using System;
using System.Collections.ObjectModel;
using System.Windows;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class PayrollDetailsDialog : Window
    {
        private readonly Payroll _record;

        public PayrollDetailsDialog(Payroll record)
        {
            InitializeComponent();
            _record = record;
            LoadDetails();
        }

        private void LoadDetails()
        {
            PayrollIdText.Text = _record.PayrollId.ToString();
            PeriodText.Text = _record.Period;
            ProcessedDateText.Text = _record.ProcessedDate.ToString("MMMM dd, yyyy");
            ProcessedByText.Text = _record.ProcessedBy;
            TotalAmountText.Text = $"₱{_record.TotalAmount:N2}";

            var employees = new ObservableCollection<PayrollEmployeeDetail>();

            var employeeName = _record.Employee != null ? _record.Employee.FullName : $"Employee #{_record.EmployeeId}";
            var position = _record.Employee != null ? _record.Employee.Position : string.Empty;
            var grossPay = _record.BasicSalary + _record.Benefits;
            var deductions = _record.Deductions;
            var netPay = _record.NetPay;

            // Reconstruct time-based vs statutory deductions using current payroll settings
            decimal timeBased = 0m;
            decimal statutory = 0m;

            try
            {
                var settingsService = new PayrollSettingsService();
                var settings = settingsService.GetSettings();

                decimal deductionRate = settings.TotalDeductionRate / 100m;
                decimal expectedRegularPay = _record.BasicSalary;
                decimal overtimePay = _record.Benefits;

                if (deductionRate > 0m && deductionRate < 1m)
                {
                    timeBased = (deductions - (expectedRegularPay + overtimePay) * deductionRate) / (1m - deductionRate);
                    statutory = deductions - timeBased;
                }
                else
                {
                    statutory = (expectedRegularPay + overtimePay) * deductionRate;
                    timeBased = deductions - statutory;
                }

                if (timeBased < 0m) timeBased = 0m;
                if (statutory < 0m) statutory = 0m;
            }
            catch
            {
                timeBased = 0m;
                statutory = deductions;
            }

            TimeBasedDeductionsText.Text = $"₱{timeBased:N2}";
            StatutoryDeductionsText.Text = $"₱{statutory:N2}";
            TotalDeductionsText.Text = $"₱{deductions:N2}";

            employees.Add(new PayrollEmployeeDetail
            {
                Name = employeeName,
                Position = position,
                GrossPay = grossPay,
                Deductions = deductions,
                NetPay = netPay,
                TimeBasedDeductions = timeBased,
                StatutoryDeductions = statutory
            });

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
        public decimal TimeBasedDeductions { get; set; }
        public decimal StatutoryDeductions { get; set; }
    }
}
