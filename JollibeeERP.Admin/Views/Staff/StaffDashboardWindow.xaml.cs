using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using JollibeeERP.Models;
using JollibeeERP.Services;
using JollibeeERP.Views.Admin;

namespace JollibeeERP.Views.Staff
{
    public partial class StaffDashboardWindow : Window
    {
        private readonly EmployeeService _employeeService;
        private readonly LeaveService _leaveService;
        private DispatcherTimer _clockTimer;
        private DispatcherTimer _statusTimer;
        private int _currentEmployeeId;
        private bool _isClockedIn = false;
        private DateTime? _clockInTime;

        public StaffDashboardWindow()
        {
            InitializeComponent();
            
            _employeeService = ServiceProvider.GetEmployeeService();
            _leaveService = ServiceProvider.GetLeaveService();
            
            // Initialize timers
            _clockTimer = new DispatcherTimer();
            _clockTimer.Interval = TimeSpan.FromSeconds(1);
            _clockTimer.Tick += ClockTimer_Tick;
            _clockTimer.Start();

            _statusTimer = new DispatcherTimer();
            _statusTimer.Interval = TimeSpan.FromSeconds(30);
            _statusTimer.Tick += StatusTimer_Tick;
            _statusTimer.Start();

            Loaded += StaffDashboardWindow_Loaded;
        }

        private async void StaffDashboardWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadUserInfoAsync();
            await LoadTodayScheduleAsync();
            await LoadLeaveBalanceAsync();
            await CheckClockStatusAsync();
            await LoadRecentActivityAsync();
        }

        private async Task LoadUserInfoAsync()
        {
            try
            {
                var currentUser = AuthenticationService.CurrentUser;
                if (currentUser != null && currentUser.EmployeeId.HasValue)
                {
                    _currentEmployeeId = currentUser.EmployeeId.Value;
                    
                    var employee = await _employeeService.GetEmployeeByIdAsync(_currentEmployeeId);
                    if (employee != null)
                    {
                        WelcomeText.Text = $"Welcome, {employee.FirstName} {employee.LastName}!";
                        PositionText.Text = $"{employee.Position} - {employee.Department}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading user info: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadTodayScheduleAsync()
        {
            try
            {
                var schedule = await _employeeService.GetTodayScheduleAsync(_currentEmployeeId);
                
                if (schedule != null)
                {
                    // Format TimeSpan to 12-hour format with AM/PM
                    var startTime = DateTime.Today.Add(schedule.ShiftStart).ToString("hh:mm tt");
                    var endTime = DateTime.Today.Add(schedule.ShiftEnd).ToString("hh:mm tt");
                    ShiftTimeText.Text = $"{startTime} - {endTime}";
                    BranchText.Text = schedule.Branch ?? "Main Branch";
                    RoleText.Text = schedule.Role ?? "Staff";
                }
                else
                {
                    ShiftTimeText.Text = "No shift scheduled";
                    BranchText.Text = "--";
                    RoleText.Text = "--";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading schedule: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadLeaveBalanceAsync()
        {
            try
            {
                var balance = await _leaveService.GetLeaveBalanceAsync(_currentEmployeeId, DateTime.Now.Year);
                
                if (balance != null)
                {
                    SickLeaveText.Text = $"{balance.SickLeaveRemaining} days";
                    VacationLeaveText.Text = $"{balance.VacationLeaveRemaining} days";
                    EmergencyLeaveText.Text = $"{balance.EmergencyLeaveRemaining} days";
                    PersonalLeaveText.Text = $"{balance.PersonalLeaveRemaining} days";
                }
                else
                {
                    SickLeaveText.Text = "N/A";
                    VacationLeaveText.Text = "N/A";
                    EmergencyLeaveText.Text = "N/A";
                    PersonalLeaveText.Text = "N/A";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading leave balance: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task CheckClockStatusAsync()
        {
            try
            {
                _isClockedIn = await _employeeService.IsEmployeeClockedInAsync(_currentEmployeeId);
                
                if (_isClockedIn)
                {
                    var attendance = await _employeeService.GetTodayAttendanceAsync(_currentEmployeeId);
                    if (attendance != null && attendance.TimeIn.HasValue)
                    {
                        _clockInTime = DateTime.Today.Add(attendance.TimeIn.Value);
                        ClockInTimeText.Text = attendance.TimeIn.Value.ToString(@"hh\:mm");
                        ClockStatusText.Text = "Clocked In";
                        ClockStatusText.Foreground = System.Windows.Media.Brushes.Green;
                        
                        ClockInButton.IsEnabled = false;
                        ClockOutButton.IsEnabled = true;
                        
                        UpdateHoursWorked();
                    }
                }
                else
                {
                    ClockStatusText.Text = "Clocked Out";
                    ClockStatusText.Foreground = System.Windows.Media.Brushes.Red;
                    ClockInTimeText.Text = "--:--";
                    HoursWorkedText.Text = "0.00 hrs";
                    
                    ClockInButton.IsEnabled = true;
                    ClockOutButton.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking clock status: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateHoursWorked()
        {
            if (_isClockedIn && _clockInTime.HasValue)
            {
                var hoursWorked = (DateTime.Now - _clockInTime.Value).TotalHours;
                HoursWorkedText.Text = $"{hoursWorked:F2} hrs";
            }
        }

        private async Task LoadRecentActivityAsync()
        {
            try
            {
                var activities = new ObservableCollection<ActivityItem>();
                
                // Load recent attendance
                var attendances = await _employeeService.GetAttendanceByEmployeeAsync(_currentEmployeeId, 
                    DateTime.Today.AddDays(-7), DateTime.Today);
                
                foreach (var att in attendances.Take(5))
                {
                    string timeInStr = att.TimeIn.HasValue ? att.TimeIn.Value.ToString(@"hh\:mm") : "N/A";
                    string timeOutStr = att.TimeOut.HasValue ? att.TimeOut.Value.ToString(@"hh\:mm") : "N/A";
                    
                    activities.Add(new ActivityItem
                    {
                        Date = att.Date.ToString("MMM dd, yyyy"),
                        Action = "Attendance",
                        Details = $"In: {timeInStr}, Out: {timeOutStr}",
                        SortDate = att.Date
                    });
                }
                
                // Load recent leave requests
                var leaveRequests = await _leaveService.GetLeaveRequestsAsync(_currentEmployeeId);
                foreach (var leave in leaveRequests.Take(3))
                {
                    activities.Add(new ActivityItem
                    {
                        Date = leave.CreatedAt.ToString("MMM dd, yyyy"),
                        Action = "Leave Request",
                        Details = $"{leave.LeaveTypeDisplay} - {leave.StatusDisplay}",
                        SortDate = leave.CreatedAt
                    });
                }
                
                RecentActivityDataGrid.ItemsSource = activities.OrderByDescending(a => a.SortDate);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading recent activity: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClockTimer_Tick(object? sender, EventArgs e)
        {
            CurrentTimeText.Text = DateTime.Now.ToString("hh:mm:ss tt");
            
            if (_isClockedIn)
            {
                UpdateHoursWorked();
            }
        }

        private async void StatusTimer_Tick(object? sender, EventArgs e)
        {
            await CheckClockStatusAsync();
        }

        private async void ClockIn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = await _employeeService.ClockInAsync(_currentEmployeeId);
                
                if (result.Success)
                {
                    MessageBox.Show(result.Message, "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    await CheckClockStatusAsync();
                    await LoadRecentActivityAsync();
                }
                else
                {
                    MessageBox.Show(result.Message, "Clock In Failed", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error clocking in: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ClockOut_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var confirmResult = MessageBox.Show(
                    "Are you sure you want to clock out?",
                    "Confirm Clock Out",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (confirmResult == MessageBoxResult.Yes)
                {
                    var result = await _employeeService.ClockOutAsync(_currentEmployeeId);
                    
                    if (result.Success)
                    {
                        MessageBox.Show(result.Message, "Success", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        
                        await CheckClockStatusAsync();
                        await LoadRecentActivityAsync();
                    }
                    else
                    {
                        MessageBox.Show(result.Message, "Clock Out Failed", 
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error clocking out: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void RequestLeave_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new RequestLeaveDialog(_currentEmployeeId);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    // Refresh leave balance and recent activity sequentially to avoid
                    // running multiple EF Core operations on the same DbContext at once.
                    await LoadLeaveBalanceAsync();
                    await LoadRecentActivityAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error refreshing data after leave request: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ViewSchedule_Click(object sender, RoutedEventArgs e)
        {
            var window = new MyScheduleWindow(_currentEmployeeId);
            window.Show();
        }

        private void ViewAttendance_Click(object sender, RoutedEventArgs e)
        {
            var window = new MyAttendanceWindow(_currentEmployeeId);
            window.Show();
        }

        private void ViewLeaveRequests_Click(object sender, RoutedEventArgs e)
        {
            var window = new MyLeaveRequestsWindow(_currentEmployeeId);
            window.Show();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _clockTimer.Stop();
                _statusTimer.Stop();
                
                AuthenticationService.LogoutStatic();
                
                var loginWindow = new AdminLoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _clockTimer?.Stop();
            _statusTimer?.Stop();
            base.OnClosed(e);
        }
    }

    // Helper class for recent activity
    public class ActivityItem
    {
        public string Date { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public DateTime SortDate { get; set; }
    }
}
