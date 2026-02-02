using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace JollibeeERP.Views.Admin
{
    public partial class PayrollGeneratorDialog : Window
    {
        private ObservableCollection<PayrollEmployee> employees;

        public PayrollGeneratorDialog()
        {
            InitializeComponent();
            LoadEmployees();
            StartDatePicker.SelectedDate = DateTime.Now.AddDays(-15);
            EndDatePicker.SelectedDate = DateTime.Now;
        }

        private void LoadEmployees()
        {
            employees = new ObservableCollection<PayrollEmployee>
            {
                new PayrollEmployee { EmployeeId = "EMP001", Name = "Juan Dela Cruz", Position = "Manager", BaseSalary = 35000, DaysWorked = 22, OvertimeHours = 5 },
                new PayrollEmployee { EmployeeId = "EMP002", Name = "Maria Santos", Position = "Cashier", BaseSalary = 18000, DaysWorked = 22, OvertimeHours = 3 },
                new PayrollEmployee { EmployeeId = "EMP003", Name = "Pedro Garcia", Position = "Cook", BaseSalary = 20000, DaysWorked = 22, OvertimeHours = 8 },
                new PayrollEmployee { EmployeeId = "EMP004", Name = "Ana Reyes", Position = "Server", BaseSalary = 16000, DaysWorked = 20, OvertimeHours = 2 },
                new PayrollEmployee { EmployeeId = "EMP005", Name = "Carlos Mendoza", Position = "Crew", BaseSalary = 15000, DaysWorked = 22, OvertimeHours = 4 },
            };

            EmployeePayrollGrid.ItemsSource = employees;
        }

        private void SelectAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (var emp in employees)
            {
                emp.IsSelected = true;
            }
            EmployeePayrollGrid.Items.Refresh();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            var selectedEmployees = employees.Where(e => e.IsSelected).ToList();
            
            if (selectedEmployees.Count == 0)
            {
                MessageBox.Show("Please select at least one employee.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal totalBase = 0;
            decimal totalOvertime = 0;
            decimal totalDeductions = 0;

            foreach (var emp in selectedEmployees)
            {
                decimal dailyRate = emp.BaseSalary / 22m;
                decimal salary = dailyRate * emp.DaysWorked;
                decimal overtimePay = (dailyRate / 8m) * 1.25m * emp.OvertimeHours;
                decimal grossPay = salary + overtimePay;
                decimal deductions = grossPay * 0.15m; // 15% deductions (SSS, PhilHealth, Pag-IBIG, Tax)

                totalBase += salary;
                totalOvertime += overtimePay;
                totalDeductions += deductions;
            }

            TotalEmployeesText.Text = selectedEmployees.Count.ToString();
            TotalBaseSalaryText.Text = $"₱{totalBase:N2}";
            TotalOvertimeText.Text = $"₱{totalOvertime:N2}";
            TotalDeductionsText.Text = $"₱{totalDeductions:N2}";
            NetPayrollText.Text = $"₱{(totalBase + totalOvertime - totalDeductions):N2}";
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Payroll data would be exported to Excel format.", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ProcessPayroll_Click(object sender, RoutedEventArgs e)
        {
            var selectedEmployees = employees.Where(e => e.IsSelected).ToList();
            
            if (selectedEmployees.Count == 0)
            {
                MessageBox.Show("Please select at least one employee.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Process payroll for {selectedEmployees.Count} employees?\n\n" +
                $"Period: {StartDatePicker.SelectedDate:MMM dd, yyyy} - {EndDatePicker.SelectedDate:MMM dd, yyyy}\n" +
                $"Net Amount: {NetPayrollText.Text}\n\n" +
                "This action cannot be undone.",
                "Confirm Payroll Processing",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MessageBox.Show("Payroll processed successfully!\n\nPayment records have been generated.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

    public class PayrollEmployee : System.ComponentModel.INotifyPropertyChanged
    {
        private bool isSelected;

        public string EmployeeId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public decimal BaseSalary { get; set; }
        public int DaysWorked { get; set; }
        public int OvertimeHours { get; set; }

        public bool IsSelected
        {
            get => isSelected;
            set
            {
                isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
            }
        }

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}
