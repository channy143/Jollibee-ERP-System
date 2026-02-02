using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class HumanResourcesView : Page
    {
        private readonly EmployeeService _employeeService;
        private ObservableCollection<Employee> allEmployees;
        private ObservableCollection<Employee> filteredEmployees;
        private ObservableCollection<Attendance> allAttendance;
        private ObservableCollection<Schedule> allSchedules;
        private ObservableCollection<LeaveRequest> allLeaveRequests;

        public HumanResourcesView()
        {
            InitializeComponent();
            _employeeService = ServiceProvider.GetEmployeeService();
            
            allEmployees = new ObservableCollection<Employee>();
            filteredEmployees = new ObservableCollection<Employee>();
            allAttendance = new ObservableCollection<Attendance>();
            allSchedules = new ObservableCollection<Schedule>();
            allLeaveRequests = new ObservableCollection<LeaveRequest>();

            // Set default dates
            AttendanceStartDate.SelectedDate = DateTime.Today.AddDays(-7);
            AttendanceEndDate.SelectedDate = DateTime.Today;
            ScheduleStartDate.SelectedDate = DateTime.Today;
            ScheduleEndDate.SelectedDate = DateTime.Today.AddDays(7);

            Loaded += HumanResourcesView_Loaded;
        }

        private async void HumanResourcesView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadEmployeesAsync();
            await LoadAttendanceAsync();
            await LoadSchedulesAsync();
            await LoadLeaveRequestsAsync();
            PopulateEmployeeFilters();
        }

        // EMPLOYEES TAB
        private async Task LoadEmployeesAsync()
        {
            try
            {
                // Use fresh service instance to avoid DataReader conflicts
                using (var context = new Services.DatabaseContext())
                {
                    var employeeService = new EmployeeService(context);
                    var employees = await employeeService.GetAllEmployeesAsync();
                    
                    allEmployees.Clear();
                    filteredEmployees.Clear();
                    
                    foreach (var employee in employees)
                    {
                        allEmployees.Add(employee);
                        filteredEmployees.Add(employee);
                    }

                    EmployeesDataGrid.ItemsSource = filteredEmployees;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading employees: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EmployeeSearch_Changed(object sender, TextChangedEventArgs e)
        {
            var searchText = EmployeeSearchBox.Text.ToLower();
            filteredEmployees.Clear();

            var filtered = string.IsNullOrWhiteSpace(searchText)
                ? allEmployees
                : allEmployees.Where(emp =>
                    emp.FullName.ToLower().Contains(searchText) ||
                    emp.EmployeeCode.ToLower().Contains(searchText) ||
                    emp.Position.ToLower().Contains(searchText) ||
                    emp.Department.ToLower().Contains(searchText));

            foreach (var employee in filtered)
            {
                filteredEmployees.Add(employee);
            }
        }

        private async void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddEmployeeDialog();
            if (dialog.ShowDialog() == true)
            {
                var newEmployee = new Employee
                {
                    EmployeeCode = dialog.EmployeeId,
                    FirstName = dialog.FullName.Split(' ')[0],
                    LastName = dialog.FullName.Contains(' ') ? dialog.FullName.Substring(dialog.FullName.IndexOf(' ') + 1) : "",
                    Position = dialog.Position,
                    Department = dialog.Department,
                    Phone = dialog.Contact,
                    Email = dialog.Email,
                    Status = "active",
                    HireDate = dialog.HireDate,
                    Salary = dialog.Salary
                };

                var result = await _employeeService.AddEmployeeWithUserAsync(
                    newEmployee,
                    dialog.Username,
                    dialog.Password,
                    dialog.Role);

                if (result.Success)
                {
                    await LoadEmployeesAsync();
                    PopulateEmployeeFilters();
                    MessageBox.Show($"Employee {dialog.FullName} and user account have been added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ViewEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Employee employee)
            {
                var dialog = new ViewEmployeeDialog(employee);
                dialog.ShowDialog();
            }
        }

        private void EditEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Employee employee)
            {
                var dialog = new EditEmployeeDialog(employee);
                if (dialog.ShowDialog() == true)
                {
                    _ = LoadEmployeesAsync();
                }
            }
        }

        private async void DeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Employee employee)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete {employee.FullName}?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    var success = await _employeeService.DeleteEmployeeAsync(employee.EmployeeId);
                    if (success)
                    {
                        MessageBox.Show("Employee deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadEmployeesAsync();
                        PopulateEmployeeFilters();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete employee.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // ATTENDANCE TAB
        private async Task LoadAttendanceAsync()
        {
            try
            {
                // Use fresh service instance to avoid DataReader conflicts
                using (var context = new Services.DatabaseContext())
                {
                    var employeeService = new EmployeeService(context);
                    var startDate = AttendanceStartDate.SelectedDate;
                    var endDate = AttendanceEndDate.SelectedDate;
                    
                    int? employeeId = null;
                    if (AttendanceEmployeeFilter.SelectedItem is ComboBoxItem item && item.Tag is int id)
                    {
                        employeeId = id;
                    }

                    var attendance = await employeeService.GetAttendanceAsync(startDate, endDate, employeeId);
                    
                    allAttendance.Clear();
                    foreach (var record in attendance)
                    {
                        allAttendance.Add(record);
                    }

                    AttendanceDataGrid.ItemsSource = allAttendance;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading attendance: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AttendanceDate_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                _ = LoadAttendanceAsync();
            }
        }

        private void AttendanceEmployee_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                _ = LoadAttendanceAsync();
            }
        }

        private void ViewDtrSummary_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (AttendanceEmployeeFilter.SelectedItem is not ComboBoxItem item || item.Tag is not int employeeId)
                {
                    MessageBox.Show("Please select a specific employee in the filter first.", "DTR Summary", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var startDate = AttendanceStartDate.SelectedDate ?? DateTime.Today;
                var endDate = AttendanceEndDate.SelectedDate ?? startDate;

                if (endDate < startDate)
                {
                    MessageBox.Show("End date cannot be earlier than start date.", "DTR Summary", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var employee = allEmployees.FirstOrDefault(emp => emp.EmployeeId == employeeId);
                var name = employee?.FullName ?? $"Employee #{employeeId}";

                var dialog = new DtrSummaryDialog(employeeId, name, startDate, endDate);
                dialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening DTR summary: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RecordAttendance_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new RecordAttendanceDialog();
            if (dialog.ShowDialog() == true)
            {
                _ = LoadAttendanceAsync();
            }
        }

        private void EditAttendance_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Attendance attendance)
            {
                var dialog = new RecordAttendanceDialog(attendance);
                if (dialog.ShowDialog() == true)
                {
                    _ = LoadAttendanceAsync();
                }
            }
        }

        // SCHEDULES TAB
        private async Task LoadSchedulesAsync()
        {
            try
            {
                // Use fresh service instance to avoid DataReader conflicts
                using (var context = new Services.DatabaseContext())
                {
                    var employeeService = new EmployeeService(context);
                    var startDate = ScheduleStartDate.SelectedDate;
                    var endDate = ScheduleEndDate.SelectedDate;
                    
                    int? employeeId = null;
                    if (ScheduleEmployeeFilter.SelectedItem is ComboBoxItem item && item.Tag is int id)
                    {
                        employeeId = id;
                    }

                    var schedules = await employeeService.GetSchedulesAsync(startDate, endDate, employeeId);
                    
                    allSchedules.Clear();
                    foreach (var schedule in schedules)
                    {
                        allSchedules.Add(schedule);
                    }

                    SchedulesDataGrid.ItemsSource = allSchedules;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading schedules: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ScheduleDate_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                _ = LoadSchedulesAsync();
            }
        }

        private void ScheduleEmployee_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                _ = LoadSchedulesAsync();
            }
        }

        private void AddSchedule_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddScheduleDialog();
            if (dialog.ShowDialog() == true)
            {
                _ = LoadSchedulesAsync();
            }
        }

        private void OpenScheduleCalendar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ScheduleEmployeeFilter.SelectedItem is not ComboBoxItem item || item.Tag is not int employeeId)
                {
                    MessageBox.Show("Please select a specific employee in the filter first.", "Schedule Calendar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var employee = allEmployees.FirstOrDefault(emp => emp.EmployeeId == employeeId);
                var name = employee?.FullName ?? $"Employee #{employeeId}";

                var dialog = new EmployeeScheduleCalendarDialog(employeeId, name);
                if (dialog.ShowDialog() == true)
                {
                    _ = LoadSchedulesAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening schedule calendar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditSchedule_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Schedule schedule)
            {
                var dialog = new AddScheduleDialog(schedule);
                if (dialog.ShowDialog() == true)
                {
                    _ = LoadSchedulesAsync();
                }
            }
        }

        private async void DeleteSchedule_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Schedule schedule)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete this schedule for {schedule.Employee.FullName}?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    var success = await _employeeService.DeleteScheduleAsync(schedule.ScheduleId);
                    if (success)
                    {
                        MessageBox.Show("Schedule deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadSchedulesAsync();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete schedule.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // HELPER METHODS
        private void PopulateEmployeeFilters()
        {
            // Populate attendance employee filter
            AttendanceEmployeeFilter.Items.Clear();
            AttendanceEmployeeFilter.Items.Add(new ComboBoxItem { Content = "All Employees" });
            
            foreach (var employee in allEmployees.Where(e => e.Status == "active"))
            {
                AttendanceEmployeeFilter.Items.Add(new ComboBoxItem 
                { 
                    Content = employee.FullName,
                    Tag = employee.EmployeeId
                });
            }
            AttendanceEmployeeFilter.SelectedIndex = 0;

            // Populate schedule employee filter
            ScheduleEmployeeFilter.Items.Clear();
            ScheduleEmployeeFilter.Items.Add(new ComboBoxItem { Content = "All Employees" });
            
            foreach (var employee in allEmployees.Where(e => e.Status == "active"))
            {
                ScheduleEmployeeFilter.Items.Add(new ComboBoxItem 
                { 
                    Content = employee.FullName,
                    Tag = employee.EmployeeId
                });
            }
            ScheduleEmployeeFilter.SelectedIndex = 0;

            // Populate leave employee filter
            LeaveEmployeeFilter.Items.Clear();
            LeaveEmployeeFilter.Items.Add(new ComboBoxItem { Content = "All Employees" });
            
            foreach (var employee in allEmployees.Where(e => e.Status == "active"))
            {
                LeaveEmployeeFilter.Items.Add(new ComboBoxItem 
                { 
                    Content = employee.FullName,
                    Tag = employee.EmployeeId
                });
            }
            LeaveEmployeeFilter.SelectedIndex = 0;
        }

        // LEAVE REQUESTS TAB
        private async Task LoadLeaveRequestsAsync()
        {
            try
            {
                using (var context = new Services.DatabaseContext())
                {
                    var leaveService = new LeaveService(context);
                    
                    string? status = null;
                    if (LeaveStatusFilter.SelectedItem is ComboBoxItem statusItem && statusItem.Tag != null)
                    {
                        status = statusItem.Tag.ToString();
                    }

                    int? employeeId = null;
                    if (LeaveEmployeeFilter.SelectedItem is ComboBoxItem empItem && empItem.Tag is int id)
                    {
                        employeeId = id;
                    }

                    var leaveRequests = await leaveService.GetLeaveRequestsAsync(employeeId, status);
                    
                    allLeaveRequests.Clear();
                    foreach (var request in leaveRequests)
                    {
                        allLeaveRequests.Add(request);
                    }

                    LeaveRequestsDataGrid.ItemsSource = allLeaveRequests;

                    // Update pending count
                    var pendingCount = allLeaveRequests.Count(lr => lr.Status == "pending");
                    PendingCountText.Text = $"{pendingCount} Pending Request{(pendingCount != 1 ? "s" : "")}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading leave requests: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LeaveStatus_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                _ = LoadLeaveRequestsAsync();
            }
        }

        private void LeaveEmployee_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                _ = LoadLeaveRequestsAsync();
            }
        }

        private async void ViewLeaveRequest_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is LeaveRequest leaveRequest)
            {
                var dialog = new LeaveRequestDetailsDialog(leaveRequest);
                dialog.ShowDialog();
                await LoadLeaveRequestsAsync();
            }
        }

        private async void ApproveLeave_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is LeaveRequest leaveRequest)
            {
                var result = MessageBox.Show(
                    $"Approve leave request for {leaveRequest.EmployeeName}?\n\n" +
                    $"Type: {leaveRequest.LeaveTypeDisplay}\n" +
                    $"Dates: {leaveRequest.DateRange}\n" +
                    $"Days: {leaveRequest.DaysCount}",
                    "Approve Leave Request",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    using (var context = new Services.DatabaseContext())
                    {
                        var leaveService = new LeaveService(context);
                        var approveResult = await leaveService.ApproveLeaveRequestAsync(
                            leaveRequest.LeaveRequestId,
                            AuthenticationService.CurrentUser?.UserId ?? 0,
                            "Approved by admin"
                        );

                        if (approveResult.Success)
                        {
                            MessageBox.Show(approveResult.Message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            await LoadLeaveRequestsAsync();
                        }
                        else
                        {
                            MessageBox.Show(approveResult.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }

        private async void RejectLeave_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is LeaveRequest leaveRequest)
            {
                var dialog = new RejectLeaveDialog();
                if (dialog.ShowDialog() == true)
                {
                    using (var context = new Services.DatabaseContext())
                    {
                        var leaveService = new LeaveService(context);
                        var rejectResult = await leaveService.RejectLeaveRequestAsync(
                            leaveRequest.LeaveRequestId,
                            AuthenticationService.CurrentUser?.UserId ?? 0,
                            dialog.RejectionReason
                        );

                        if (rejectResult.Success)
                        {
                            MessageBox.Show(rejectResult.Message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            await LoadLeaveRequestsAsync();
                        }
                        else
                        {
                            MessageBox.Show(rejectResult.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }
    }
}
