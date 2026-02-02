using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Staff
{
    public partial class MyAttendanceWindow : Window
    {
        private readonly EmployeeService _employeeService;
        private readonly int _employeeId;
        private ObservableCollection<AttendanceDisplay> _attendances;

        public MyAttendanceWindow(int employeeId)
        {
            InitializeComponent();
            _employeeService = ServiceProvider.GetEmployeeService();
            _employeeId = employeeId;
            _attendances = new ObservableCollection<AttendanceDisplay>();

            // Set default date range (last 30 days)
            EndDatePicker.SelectedDate = DateTime.Today;
            StartDatePicker.SelectedDate = DateTime.Today.AddDays(-30);

            Loaded += MyAttendanceWindow_Loaded;
        }

        private async void MyAttendanceWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadEmployeeInfoAsync();
            await LoadAttendanceAsync();
        }

        private async Task LoadEmployeeInfoAsync()
        {
            try
            {
                var employee = await _employeeService.GetEmployeeByIdAsync(_employeeId);
                if (employee != null)
                {
                    EmployeeNameText.Text = $"{employee.FirstName} {employee.LastName} - {employee.Position}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading employee info: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadAttendanceAsync()
        {
            try
            {
                var startDate = StartDatePicker.SelectedDate ?? DateTime.Today.AddDays(-30);
                var endDate = EndDatePicker.SelectedDate ?? DateTime.Today;

                var attendances = await _employeeService.GetAttendanceByEmployeeAsync(
                    _employeeId, startDate, endDate);

                _attendances.Clear();
                foreach (var att in attendances)
                {
                    bool isLate = att.Status == "late";
                    _attendances.Add(new AttendanceDisplay
                    {
                        Date = att.Date,
                        DateDisplay = att.Date.ToString("MMM dd, yyyy"),
                        DayOfWeek = att.Date.ToString("dddd"),
                        TimeIn = att.TimeIn,
                        TimeOut = att.TimeOut,
                        TimeInDisplay = att.TimeIn.HasValue ? att.TimeIn.Value.ToString(@"hh\:mm") + " " + 
                            (att.TimeIn.Value.Hours < 12 ? "AM" : "PM") : "N/A",
                        TimeOutDisplay = att.TimeOut.HasValue ? att.TimeOut.Value.ToString(@"hh\:mm") + " " + 
                            (att.TimeOut.Value.Hours < 12 ? "AM" : "PM") : "N/A",
                        HoursWorked = att.HoursWorked,
                        HoursWorkedDisplay = att.HoursWorked.HasValue 
                            ? FormatHoursWithMinutes(att.HoursWorked.Value) 
                            : "N/A",
                        IsLate = isLate,
                        Status = att.Status,
                        StatusDisplay = isLate ? "⏰ Late" : "✅ On Time",
                        Notes = att.Notes ?? ""
                    });
                }

                AttendanceDataGrid.ItemsSource = _attendances;
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading attendance: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateSummary()
        {
            var presentCount = _attendances.Count(a => a.Status == "present");
            var lateCount = _attendances.Count(a => a.IsLate);
            var totalHours = _attendances.Where(a => a.HoursWorked.HasValue)
                                        .Sum(a => a.HoursWorked.Value);

            PresentCountText.Text = presentCount.ToString();
            LateCountText.Text = lateCount.ToString();
            TotalHoursText.Text = FormatHoursWithMinutes(totalHours);
            RecordCountText.Text = $"Showing {_attendances.Count} record(s)";
        }

        private async void Filter_Click(object sender, RoutedEventArgs e)
        {
            await LoadAttendanceAsync();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private static string FormatHoursWithMinutes(decimal hours)
        {
            if (hours <= 0)
            {
                return "0h 00m";
            }

            var totalMinutes = (int)Math.Round(hours * 60m, MidpointRounding.AwayFromZero);
            var wholeHours = totalMinutes / 60;
            var minutes = totalMinutes % 60;
            return $"{wholeHours}h {minutes:D2}m";
        }
    }

    // Helper class for display
    public class AttendanceDisplay
    {
        public DateTime Date { get; set; }
        public string DateDisplay { get; set; } = string.Empty;
        public string DayOfWeek { get; set; } = string.Empty;
        public TimeSpan? TimeIn { get; set; }
        public TimeSpan? TimeOut { get; set; }
        public string TimeInDisplay { get; set; } = string.Empty;
        public string TimeOutDisplay { get; set; } = string.Empty;
        public decimal? HoursWorked { get; set; }
        public string HoursWorkedDisplay { get; set; } = string.Empty;
        public bool IsLate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string StatusDisplay { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
