using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class RecordAttendanceDialog : Window
    {
        private readonly EmployeeService _employeeService;
        private Attendance? _existingAttendance;

        public RecordAttendanceDialog(Attendance? attendance = null)
        {
            InitializeComponent();
            _employeeService = ServiceProvider.GetEmployeeService();
            _existingAttendance = attendance;
            
            DatePicker.SelectedDate = DateTime.Today;
            
            Loaded += RecordAttendanceDialog_Loaded;
        }

        private async void RecordAttendanceDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadEmployeesAsync();
            
            if (_existingAttendance != null)
            {
                Title = "Edit Attendance";
                LoadAttendanceData();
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

        private void LoadAttendanceData()
        {
            if (_existingAttendance == null) return;

            EmployeeComboBox.SelectedItem = EmployeeComboBox.Items.Cast<Employee>()
                .FirstOrDefault(e => e.EmployeeId == _existingAttendance.EmployeeId);
            
            DatePicker.SelectedDate = _existingAttendance.Date;
            
            if (_existingAttendance.TimeIn.HasValue)
                TimeInTextBox.Text = _existingAttendance.TimeIn.Value.ToString(@"hh\:mm");
            
            if (_existingAttendance.TimeOut.HasValue)
                TimeOutTextBox.Text = _existingAttendance.TimeOut.Value.ToString(@"hh\:mm");
            
            StatusComboBox.SelectedItem = StatusComboBox.Items.Cast<System.Windows.Controls.ComboBoxItem>()
                .FirstOrDefault(item => item.Content.ToString() == _existingAttendance.Status);
            
            NotesTextBox.Text = _existingAttendance.Notes ?? "";
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var employee = EmployeeComboBox.SelectedItem as Employee;
                var date = DatePicker.SelectedDate!.Value;
                var status = (StatusComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "present";

                TimeSpan? timeIn = null;
                TimeSpan? timeOut = null;
                decimal? hoursWorked = null;

                if (!string.IsNullOrWhiteSpace(TimeInTextBox.Text))
                {
                    if (TimeSpan.TryParse(TimeInTextBox.Text, out var parsedTimeIn))
                        timeIn = parsedTimeIn;
                }

                if (!string.IsNullOrWhiteSpace(TimeOutTextBox.Text))
                {
                    if (TimeSpan.TryParse(TimeOutTextBox.Text, out var parsedTimeOut))
                        timeOut = parsedTimeOut;
                }

                // Calculate hours worked
                if (timeIn.HasValue && timeOut.HasValue)
                {
                    hoursWorked = await _employeeService.CalculateHoursWorked(timeIn.Value, timeOut.Value);
                }

                var attendance = new Attendance
                {
                    EmployeeId = employee!.EmployeeId,
                    Date = date,
                    TimeIn = timeIn,
                    TimeOut = timeOut,
                    HoursWorked = hoursWorked,
                    Status = status,
                    Notes = NotesTextBox.Text
                };

                var result = await _employeeService.RecordAttendanceAsync(attendance);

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
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving attendance: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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

            if (StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a status.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
