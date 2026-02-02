using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class AddScheduleDialog : Window
    {
        private readonly EmployeeService _employeeService;
        private Schedule? _existingSchedule;

        public AddScheduleDialog(Schedule? schedule = null)
        {
            InitializeComponent();
            _employeeService = ServiceProvider.GetEmployeeService();
            _existingSchedule = schedule;
            
            DatePicker.SelectedDate = DateTime.Today;
            if (_existingSchedule == null)
            {
                var today = DateTime.Today;
                ShiftStartTextBox.SelectedTime = today.AddHours(8);
                ShiftEndTextBox.SelectedTime = today.AddHours(17);
            }
            
            Loaded += AddScheduleDialog_Loaded;
        }

        private async void AddScheduleDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadEmployeesAsync();
            
            if (_existingSchedule != null)
            {
                Title = "Edit Schedule";
                LoadScheduleData();
            }
        }

        private async Task LoadEmployeesAsync()
        {
            try
            {
                var employees = await _employeeService.GetAllEmployeesAsync();
                var activeEmployees = employees.Where(e => e.Status == "active").ToList();
                
                EmployeeComboBox.ItemsSource = activeEmployees;
                
                if (activeEmployees.Any())
                {
                    EmployeeComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading employees: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadScheduleData()
        {
            if (_existingSchedule == null) return;

            EmployeeComboBox.SelectedItem = EmployeeComboBox.Items.Cast<Employee>()
                .FirstOrDefault(e => e.EmployeeId == _existingSchedule.EmployeeId);
            
            DatePicker.SelectedDate = _existingSchedule.Date;
            var baseDate = _existingSchedule.Date.Date;
            ShiftStartTextBox.SelectedTime = baseDate + _existingSchedule.ShiftStart;
            ShiftEndTextBox.SelectedTime = baseDate + _existingSchedule.ShiftEnd;
            
            BranchComboBox.SelectedItem = BranchComboBox.Items.Cast<System.Windows.Controls.ComboBoxItem>()
                .FirstOrDefault(item => item.Content.ToString() == _existingSchedule.Branch);
            
            StatusComboBox.SelectedItem = StatusComboBox.Items.Cast<System.Windows.Controls.ComboBoxItem>()
                .FirstOrDefault(item => item.Content.ToString() == _existingSchedule.Status);
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var employee = EmployeeComboBox.SelectedItem as Employee;
                var date = DatePicker.SelectedDate!.Value;
                var branch = (BranchComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "Main Branch";
                var status = (StatusComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "scheduled";

                if (!ShiftStartTextBox.SelectedTime.HasValue)
                {
                    MessageBox.Show("Please select shift start time.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!ShiftEndTextBox.SelectedTime.HasValue)
                {
                    MessageBox.Show("Please select shift end time.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var shiftStart = ShiftStartTextBox.SelectedTime.Value.TimeOfDay;
                var shiftEnd = ShiftEndTextBox.SelectedTime.Value.TimeOfDay;

                shiftStart = RoundToQuarterHour(shiftStart);
                shiftEnd = RoundToQuarterHour(shiftEnd);

                if (shiftEnd <= shiftStart)
                {
                    MessageBox.Show("Shift end time must be after shift start time.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_existingSchedule != null)
                {
                    // Update existing schedule
                    _existingSchedule.EmployeeId = employee!.EmployeeId;
                    _existingSchedule.Date = date;
                    _existingSchedule.ShiftStart = shiftStart;
                    _existingSchedule.ShiftEnd = shiftEnd;
                    _existingSchedule.Branch = branch;
                    _existingSchedule.Status = status;

                    var result = await _employeeService.UpdateScheduleAsync(_existingSchedule);

                    if (result.Success)
                    {
                        MessageBox.Show(result.Message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    // Add new schedule
                    var schedule = new Schedule
                    {
                        EmployeeId = employee!.EmployeeId,
                        Date = date,
                        ShiftStart = shiftStart,
                        ShiftEnd = shiftEnd,
                        Branch = branch,
                        Status = status
                    };

                    var result = await _employeeService.AddScheduleAsync(schedule);

                    if (result.Success)
                    {
                        MessageBox.Show(result.Message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving schedule: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput()
        {
            if (EmployeeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select an employee.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!DatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select a date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!ShiftStartTextBox.SelectedTime.HasValue)
            {
                MessageBox.Show("Please select shift start time.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!ShiftEndTextBox.SelectedTime.HasValue)
            {
                MessageBox.Show("Please select shift end time.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (BranchComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a branch.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a status.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private static TimeSpan RoundToQuarterHour(TimeSpan time)
        {
            var totalMinutes = (int)Math.Round(time.TotalMinutes / 15.0) * 15;

            if (totalMinutes < 0)
                totalMinutes = 0;

            var maxMinutes = (24 * 60) - 15;
            if (totalMinutes > maxMinutes)
                totalMinutes = maxMinutes;

            return TimeSpan.FromMinutes(totalMinutes);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
