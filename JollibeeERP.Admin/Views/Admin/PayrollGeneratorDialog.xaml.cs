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
    public partial class PayrollGeneratorDialog : Window
    {
        private ObservableCollection<PayrollEmployee> employees;
        private readonly EmployeeService _employeeService;
        private readonly PayrollService _payrollService;
        private readonly PayrollSettingsService _payrollSettingsService = new PayrollSettingsService();

        public PayrollGeneratorDialog()
        {
            InitializeComponent();
            _employeeService = ServiceProvider.GetEmployeeService();
            _payrollService = ServiceProvider.GetPayrollService();
            StartDatePicker.SelectedDate = DateTime.Now.AddDays(-15);
            EndDatePicker.SelectedDate = DateTime.Now;
            Loaded += PayrollGeneratorDialog_Loaded;
        }

        private async void PayrollGeneratorDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadEmployeesAsync();
        }

        private async void PayrollPeriod_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            await LoadEmployeesAsync();
        }

        private async Task LoadEmployeesAsync()
        {
            try
            {
                var periodStart = (StartDatePicker.SelectedDate ?? DateTime.Now.AddDays(-15)).Date;
                var periodEnd = (EndDatePicker.SelectedDate ?? DateTime.Now).Date;

                if (periodEnd < periodStart)
                {
                    MessageBox.Show("End date cannot be earlier than start date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var allEmployees = await _employeeService.GetAllEmployeesAsync();
                var activeEmployees = allEmployees.Where(e => e.Status == "active").ToList();

                var settings = _payrollSettingsService.GetSettings();

                employees = new ObservableCollection<PayrollEmployee>();

                foreach (var emp in activeEmployees)
                {
                    var dtrSummary = await _employeeService.GetDtrSummaryAsync(emp.EmployeeId, periodStart, periodEnd);

                    decimal regularHours = 0m;
                    decimal overtimeHours = 0m;
                    int scheduledDays = 0;

                    foreach (var day in dtrSummary)
                    {
                        if (string.Equals(day.Status, "on_leave", StringComparison.OrdinalIgnoreCase))
                            continue;

                        if (day.ScheduledIn.HasValue || day.ScheduledOut.HasValue)
                        {
                            scheduledDays++;
                        }

                        decimal dailyHours = day.HoursWorked;
                        if (dailyHours <= 0)
                            continue;

                        decimal dailyOvertime = day.OvertimeHours;
                        if (dailyOvertime < 0)
                            dailyOvertime = 0;

                        decimal dailyRegular = dailyHours - dailyOvertime;
                        if (dailyRegular < 0)
                            dailyRegular = 0;

                        if (dailyRegular > settings.WorkingHoursPerDay)
                            dailyRegular = settings.WorkingHoursPerDay;

                        regularHours += dailyRegular;
                        overtimeHours += dailyOvertime;
                    }

                    decimal monthlyHours = settings.WorkingDaysPerMonth * settings.WorkingHoursPerDay;
                    decimal hourlyRate = emp.Salary > 0 && monthlyHours > 0
                        ? emp.Salary / monthlyHours
                        : 0m;

                    decimal otMultiplier = settings.OTRate;
                    decimal deductionRate = settings.TotalDeductionRate / 100m;

                    decimal regularPayActual = hourlyRate * regularHours;
                    decimal overtimePay = hourlyRate * otMultiplier * overtimeHours;

                    decimal expectedRegularHours = scheduledDays * settings.WorkingHoursPerDay;
                    decimal expectedRegularPay = hourlyRate * expectedRegularHours;

                    decimal timeBasedDeduction = Math.Max(0m, expectedRegularPay - regularPayActual);
                    decimal statutoryDeductions = (regularPayActual + overtimePay) * deductionRate;
                    decimal totalDeductions = timeBasedDeduction + statutoryDeductions;
                    decimal netPay = regularPayActual + overtimePay - statutoryDeductions;

                    int daysWorked = settings.WorkingHoursPerDay > 0
                        ? (int)Math.Round(regularHours / settings.WorkingHoursPerDay, MidpointRounding.AwayFromZero)
                        : 0;

                    int overtimeInt = (int)Math.Round(overtimeHours, MidpointRounding.AwayFromZero);

                    employees.Add(new PayrollEmployee
                    {
                        EmployeeDbId = emp.EmployeeId,
                        EmployeeId = emp.EmployeeCode,
                        Name = emp.FullName,
                        Position = emp.Position,
                        BaseSalary = emp.Salary,
                        DaysWorked = daysWorked,
                        OvertimeHours = overtimeInt,
                        RegularHours = regularHours,
                        OvertimeHoursDecimal = overtimeHours,
                        ExpectedRegularPay = expectedRegularPay,
                        OvertimePayAmount = overtimePay,
                        TimeBasedDeductions = timeBasedDeduction,
                        StatutoryDeductions = statutoryDeductions,
                        TotalDeductions = totalDeductions,
                        NetPayAmount = netPay
                    });
                }

                EmployeePayrollGrid.ItemsSource = employees;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading employees for payroll: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SelectAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (var emp in employees)
            {
                emp.IsSelected = true;
            }
            EmployeePayrollGrid.Items.Refresh();
        }

        private void EmployeePayrollGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EmployeePayrollGrid.SelectedItem is not PayrollEmployee emp)
            {
                return;
            }

            TotalEmployeesText.Text = "1";
            decimal regularBase = emp.NetPayAmount + emp.StatutoryDeductions - emp.OvertimePayAmount;
            if (regularBase < 0) regularBase = 0;
            TotalBaseSalaryText.Text = $"₱{regularBase:N2}";
            TotalOvertimeText.Text = $"₱{emp.OvertimePayAmount:N2}";
            TotalTimeBasedDeductionsText.Text = $"₱{emp.TimeBasedDeductions:N2}";
            TotalStatutoryDeductionsText.Text = $"₱{emp.StatutoryDeductions:N2}";
            TotalDeductionsText.Text = $"₱{emp.TotalDeductions:N2}";
            NetPayrollText.Text = $"₱{emp.NetPayAmount:N2}";
        }

        private void ViewDtr_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not PayrollEmployee emp)
            {
                return;
            }

            var periodStart = (StartDatePicker.SelectedDate ?? DateTime.Now.AddDays(-15)).Date;
            var periodEnd = (EndDatePicker.SelectedDate ?? DateTime.Now).Date;

            if (periodEnd < periodStart)
            {
                MessageBox.Show("End date cannot be earlier than start date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new DtrSummaryDialog(emp.EmployeeDbId, emp.Name, periodStart, periodEnd);
            dialog.ShowDialog();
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
            decimal totalTimeBased = 0;
            decimal totalStatutory = 0;
            decimal totalDeductions = 0;
            decimal totalNet = 0;

            foreach (var emp in selectedEmployees)
            {
                decimal regularBase = emp.NetPayAmount + emp.StatutoryDeductions - emp.OvertimePayAmount;
                if (regularBase < 0) regularBase = 0;
                totalBase += regularBase;
                totalOvertime += emp.OvertimePayAmount;
                totalTimeBased += emp.TimeBasedDeductions;
                totalStatutory += emp.StatutoryDeductions;
                totalDeductions += emp.TotalDeductions;
                totalNet += emp.NetPayAmount;
            }

            TotalEmployeesText.Text = selectedEmployees.Count.ToString();
            TotalBaseSalaryText.Text = $"₱{totalBase:N2}";
            TotalOvertimeText.Text = $"₱{totalOvertime:N2}";
            TotalTimeBasedDeductionsText.Text = $"₱{totalTimeBased:N2}";
            TotalStatutoryDeductionsText.Text = $"₱{totalStatutory:N2}";
            TotalDeductionsText.Text = $"₱{totalDeductions:N2}";
            NetPayrollText.Text = $"₱{totalNet:N2}";
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Payroll data would be exported to Excel format.", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void ProcessPayroll_Click(object sender, RoutedEventArgs e)
        {
            var selectedEmployees = employees.Where(e => e.IsSelected).ToList();
            
            if (selectedEmployees.Count == 0)
            {
                MessageBox.Show("Please select at least one employee.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var periodStart = (StartDatePicker.SelectedDate ?? DateTime.Now.AddDays(-15)).Date;
            var periodEnd = (EndDatePicker.SelectedDate ?? DateTime.Now).Date;

            if (periodEnd < periodStart)
            {
                MessageBox.Show("End date cannot be earlier than start date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Process payroll for {selectedEmployees.Count} employees?\n\n" +
                $"Period: {periodStart:MMM dd, yyyy} - {periodEnd:MMM dd, yyyy}\n" +
                $"Net Amount (preview): {NetPayrollText.Text}\n\n" +
                "This action will create payroll records for the selected employees.",
                "Confirm Payroll Processing",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            int successCount = 0;
            int existingCount = 0;
            int errorCount = 0;

            foreach (var emp in selectedEmployees)
            {
                try
                {
                    var (success, message, payroll) = await _payrollService.GeneratePayrollAsync(emp.EmployeeDbId, periodStart, periodEnd);

                    if (success)
                    {
                        successCount++;
                    }
                    else if (message.Contains("already exists"))
                    {
                        existingCount++;
                    }
                    else
                    {
                        errorCount++;
                        MessageBox.Show($"Failed to generate payroll for {emp.Name}: {message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    errorCount++;
                    MessageBox.Show($"Unexpected error generating payroll for {emp.Name}: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            if (successCount > 0)
            {
                string summary = $"Payroll processed successfully for {successCount} employee(s).";

                if (existingCount > 0)
                    summary += $"\n{existingCount} employee(s) already had payroll for this period and were skipped.";

                if (errorCount > 0)
                    summary += $"\n{errorCount} employee(s) encountered errors. Check the details shown.";

                MessageBox.Show(summary, "Payroll Processing", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("No payroll records were created. Please review the errors and try again.", "Payroll Processing", MessageBoxButton.OK, MessageBoxImage.Warning);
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

        public int EmployeeDbId { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public decimal BaseSalary { get; set; }
        public int DaysWorked { get; set; }
        public int OvertimeHours { get; set; }
        public decimal RegularHours { get; set; }
        public decimal OvertimeHoursDecimal { get; set; }

        public decimal ExpectedRegularPay { get; set; }
        public decimal OvertimePayAmount { get; set; }
        public decimal TimeBasedDeductions { get; set; }
        public decimal StatutoryDeductions { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetPayAmount { get; set; }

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
