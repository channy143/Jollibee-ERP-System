using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class EmployeeScheduleCalendarDialog : Window
    {
        private readonly int _employeeId;
        private readonly string _employeeName;
        private DateTime _currentMonth;
        private readonly EmployeeService _employeeService;
        private readonly PayrollSettingsService _settingsService;
        private PayrollSettings _settings;

        // For now, the calendar schedules against a single branch context.
        private const string DefaultBranch = "Main Branch";

        public ObservableCollection<DayScheduleViewModel> Days { get; } = new ObservableCollection<DayScheduleViewModel>();
        public string[] ShiftOptions { get; } = new[] { "None", "Morning", "Afternoon", "Evening" };

        public EmployeeScheduleCalendarDialog(int employeeId, string employeeName, DateTime? initialMonth = null)
        {
            InitializeComponent();
            _employeeId = employeeId;
            _employeeName = employeeName;
            _currentMonth = new DateTime((initialMonth ?? DateTime.Today).Year, (initialMonth ?? DateTime.Today).Month, 1);

            _employeeService = ServiceProvider.GetEmployeeService();
            _settingsService = new PayrollSettingsService();
            _settings = _settingsService.GetSettings();

            DataContext = this;

            Loaded += EmployeeScheduleCalendarDialog_Loaded;
        }

        private async void EmployeeScheduleCalendarDialog_Loaded(object? sender, RoutedEventArgs e)
        {
            EmployeeNameText.Text = _employeeName;
            WeekReferenceDatePicker.SelectedDate = _currentMonth;
            await LoadMonthAsync();
        }

        private async Task LoadMonthAsync()
        {
            try
            {
                _settings = _settingsService.GetSettings();
                MonthLabel.Text = _currentMonth.ToString("MMMM yyyy");

                Days.Clear();

                var firstOfMonth = new DateTime(_currentMonth.Year, _currentMonth.Month, 1);
                var lastOfMonth = firstOfMonth.AddMonths(1).AddDays(-1);

                // Load existing schedules for this employee and month
                var schedules = await _employeeService.GetSchedulesByEmployeeAsync(_employeeId, firstOfMonth, lastOfMonth);
                var schedulesByDate = schedules
                    .GroupBy(s => s.Date.Date)
                    .ToDictionary(g => g.Key, g => g.First());

                // Load all schedules for the month to determine which shifts are already taken by other employees
                var allSchedules = await _employeeService.GetSchedulesAsync(firstOfMonth, lastOfMonth, null);
                var takenShiftsByDate = allSchedules
                    .Where(s => s.EmployeeId != _employeeId &&
                                s.Status != "cancelled" &&
                                s.Branch == DefaultBranch)
                    .GroupBy(s => s.Date.Date)
                    .ToDictionary(
                        g => g.Key,
                        g => new HashSet<string>(
                            g.Select(s => GetShiftNameFromSchedule(s))
                             .Where(name => name != "None"))
                    );

                // Load approved leaves for highlighting
                using (var context = new DatabaseContext())
                {
                    var leaveService = new LeaveService(context);
                    var approvedLeaves = await leaveService.GetLeaveRequestsAsync(_employeeId, "approved");

                    // Build calendar grid (6 weeks x 7 days)
                    var startDisplay = firstOfMonth.AddDays(-(int)firstOfMonth.DayOfWeek);
                    for (int i = 0; i < 42; i++)
                    {
                        var date = startDisplay.AddDays(i).Date;
                        bool isCurrentMonth = date.Month == _currentMonth.Month;
                        bool isOnLeave = approvedLeaves.Any(lr => date >= lr.StartDate.Date && date <= lr.EndDate.Date);

                        schedulesByDate.TryGetValue(date, out var schedule);
                        string shiftName = GetShiftNameFromSchedule(schedule);

                        takenShiftsByDate.TryGetValue(date, out var takenForDate);

                        var vm = new DayScheduleViewModel
                        {
                            Date = date,
                            ShiftName = shiftName,
                            IsCurrentMonth = isCurrentMonth,
                            IsOnLeave = isOnLeave
                        };

                        // Initialize editable times from existing schedule if present
                        if (schedule != null)
                        {
                            vm.InitializeTimes(schedule.ShiftStart, schedule.ShiftEnd);
                        }
                        else
                        {
                            vm.InitializeTimes(null, null);
                        }

                        vm.InitializeAvailableShifts(takenForDate);

                        Days.Add(vm);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading schedule calendar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            var infoText = $"Shifts: Morning ({FormatTime(_settings.MorningShiftStart)}-{FormatTime(_settings.MorningShiftEnd)}), " +
                           $"Afternoon ({FormatTime(_settings.AfternoonShiftStart)}-{FormatTime(_settings.AfternoonShiftEnd)}), " +
                           $"Evening ({FormatTime(_settings.EveningShiftStart)}-{FormatTime(_settings.EveningShiftEnd)}).";
            ShiftsInfoText.Text = infoText;
        }

        private string GetShiftNameFromSchedule(Schedule? schedule)
        {
            if (schedule == null)
                return "None";

            var start = schedule.ShiftStart;
            var end = schedule.ShiftEnd;

            if (start == _settings.MorningShiftStart && end == _settings.MorningShiftEnd)
                return "Morning";
            if (start == _settings.AfternoonShiftStart && end == _settings.AfternoonShiftEnd)
                return "Afternoon";
            if (start == _settings.EveningShiftStart && end == _settings.EveningShiftEnd)
                return "Evening";

            // Heuristic: map based on start time if exact match not found
            if (start.Hours < 12)
                return "Morning";
            if (start.Hours < 18)
                return "Afternoon";
            return "Evening";
        }

        private (TimeSpan Start, TimeSpan End) GetShiftTimes(string shiftName)
        {
            return shiftName switch
            {
                "Morning" => (_settings.MorningShiftStart, _settings.MorningShiftEnd),
                "Afternoon" => (_settings.AfternoonShiftStart, _settings.AfternoonShiftEnd),
                "Evening" => (_settings.EveningShiftStart, _settings.EveningShiftEnd),
                _ => (TimeSpan.Zero, TimeSpan.Zero)
            };
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var firstOfMonth = new DateTime(_currentMonth.Year, _currentMonth.Month, 1);
                var lastOfMonth = firstOfMonth.AddMonths(1).AddDays(-1);

                var existing = await _employeeService.GetSchedulesByEmployeeAsync(_employeeId, firstOfMonth, lastOfMonth);
                var byDate = existing.ToDictionary(s => s.Date.Date);

                foreach (var day in Days.Where(d => d.IsCurrentMonth))
                {
                    var date = day.Date.Date;
                    var desiredShift = day.ShiftName ?? "None";

                    byDate.TryGetValue(date, out var existingSchedule);

                    if (desiredShift == "None")
                    {
                        if (existingSchedule != null)
                        {
                            await _employeeService.DeleteScheduleAsync(existingSchedule.ScheduleId);
                        }
                        continue;
                    }

                    if (existingSchedule == null)
                    {
                        if (!TryGetEffectiveTimes(day, desiredShift, out var start, out var end))
                            continue;

                        var schedule = new Schedule
                        {
                            EmployeeId = _employeeId,
                            Date = date,
                            ShiftStart = start,
                            ShiftEnd = end,
                            Branch = DefaultBranch,
                            Status = "scheduled"
                        };

                        var addResult = await _employeeService.AddScheduleAsync(schedule);
                        if (!addResult.Success)
                        {
                            MessageBox.Show($"Failed to add schedule on {date:yyyy-MM-dd}: {addResult.Message}", "Schedule", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                    else
                    {
                        if (!TryGetEffectiveTimes(day, desiredShift, out var start, out var end))
                            continue;

                        if (existingSchedule.ShiftStart != start || existingSchedule.ShiftEnd != end)
                        {
                            existingSchedule.ShiftStart = start;
                            existingSchedule.ShiftEnd = end;
                            var updateResult = await _employeeService.UpdateScheduleAsync(existingSchedule);
                            if (!updateResult.Success)
                            {
                                MessageBox.Show($"Failed to update schedule on {date:yyyy-MM-dd}: {updateResult.Message}", "Schedule", MessageBoxButton.OK, MessageBoxImage.Warning);
                            }
                        }
                    }
                }

                MessageBox.Show("Schedules have been updated.", "Schedule Calendar", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving schedules: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private async void PrevMonth_Click(object sender, RoutedEventArgs e)
        {
            _currentMonth = _currentMonth.AddMonths(-1);
            await LoadMonthAsync();
        }

        private async void NextMonth_Click(object sender, RoutedEventArgs e)
        {
            _currentMonth = _currentMonth.AddMonths(1);
            await LoadMonthAsync();
        }

        private void ApplyWeekdays_Click(object sender, RoutedEventArgs e)
        {
            var selectedShift = BulkShiftComboBox.SelectedItem as string ?? "None";

            foreach (var day in Days.Where(d => d.IsCurrentMonth && !d.IsOnLeave && IsWeekday(d.Date)))
            {
                if (day.AvailableShiftOptions.Contains(selectedShift))
                {
                    day.ShiftName = selectedShift;
                }
            }
        }

        private void ApplyWeek_Click(object sender, RoutedEventArgs e)
        {
            var selectedShift = BulkShiftComboBox.SelectedItem as string ?? "None";

            if (WeekReferenceDatePicker.SelectedDate is not DateTime referenceDate)
            {
                MessageBox.Show("Please select a reference date for the week.", "Schedule Calendar", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            referenceDate = referenceDate.Date;
            if (referenceDate.Month != _currentMonth.Month || referenceDate.Year != _currentMonth.Year)
            {
                MessageBox.Show("Reference date must be within the current month.", "Schedule Calendar", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var weekStart = referenceDate.AddDays(-(int)referenceDate.DayOfWeek);
            var weekEnd = weekStart.AddDays(6);

            foreach (var day in Days.Where(d => d.Date >= weekStart && d.Date <= weekEnd && d.IsCurrentMonth && !d.IsOnLeave))
            {
                if (day.AvailableShiftOptions.Contains(selectedShift))
                {
                    day.ShiftName = selectedShift;
                }
            }
        }

        private void ClearMonth_Click(object sender, RoutedEventArgs e)
        {
            foreach (var day in Days.Where(d => d.IsCurrentMonth && !d.IsOnLeave))
            {
                if (day.AvailableShiftOptions.Contains("None"))
                {
                    day.ShiftName = "None";
                }
            }
        }

        private static bool IsWeekday(DateTime date)
        {
            return date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday;
        }

        private static string FormatTime(TimeSpan time)
        {
            return time.ToString(@"hh\:mm");
        }

        private bool TryGetEffectiveTimes(DayScheduleViewModel day, string desiredShift, out TimeSpan start, out TimeSpan end)
        {
            // If user manually entered times, try to parse those first
            if (!string.IsNullOrWhiteSpace(day.StartTimeText) &&
                !string.IsNullOrWhiteSpace(day.EndTimeText) &&
                TimeSpan.TryParse(day.StartTimeText, out start) &&
                TimeSpan.TryParse(day.EndTimeText, out end))
            {
                return true;
            }

            // Fallback to template times based on selected shift
            (start, end) = GetShiftTimes(desiredShift);
            if (start == TimeSpan.Zero && end == TimeSpan.Zero)
            {
                return false;
            }

            day.StartTimeText = FormatTime(start);
            day.EndTimeText = FormatTime(end);
            return true;
        }

        private void TimeTextBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is not TextBox textBox || !textBox.IsEnabled)
                return;

            if (textBox.DataContext is not DayScheduleViewModel day)
                return;

            TimeSpan? initial = null;
            if (TimeSpan.TryParse(textBox.Text, out var parsed))
            {
                initial = parsed;
            }

            var dialog = new TimePickerDialog(initial);
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                var timeText = dialog.SelectedTime.ToString(@"hh\:mm");
                var tag = textBox.Tag as string;
                if (string.Equals(tag, "Start", StringComparison.OrdinalIgnoreCase))
                {
                    day.StartTimeText = timeText;
                }
                else
                {
                    day.EndTimeText = timeText;
                }
            }
        }
    }

    public class DayScheduleViewModel : System.ComponentModel.INotifyPropertyChanged
    {
        public DateTime Date { get; set; }
        public bool IsCurrentMonth { get; set; }
        public bool IsOnLeave { get; set; }

        private string _shiftName = "None";
        public string ShiftName
        {
            get => _shiftName;
            set
            {
                if (_shiftName != value)
                {
                    _shiftName = value;
                    OnPropertyChanged(nameof(ShiftName));
                    OnPropertyChanged(nameof(StatusLabel));
                }
            }
        }

        private string _startTimeText = string.Empty;
        public string StartTimeText
        {
            get => _startTimeText;
            set
            {
                if (_startTimeText != value)
                {
                    _startTimeText = value;
                    OnPropertyChanged(nameof(StartTimeText));
                }
            }
        }

        private string _endTimeText = string.Empty;
        public string EndTimeText
        {
            get => _endTimeText;
            set
            {
                if (_endTimeText != value)
                {
                    _endTimeText = value;
                    OnPropertyChanged(nameof(EndTimeText));
                }
            }
        }

        public ObservableCollection<string> AvailableShiftOptions { get; } = new ObservableCollection<string>();

        public void InitializeTimes(TimeSpan? start, TimeSpan? end)
        {
            if (start.HasValue && end.HasValue)
            {
                var startDt = DateTime.Today.Add(start.Value);
                var endDt = DateTime.Today.Add(end.Value);
                StartTimeText = startDt.ToString("hh:mm tt");
                EndTimeText = endDt.ToString("hh:mm tt");
            }
            else
            {
                StartTimeText = string.Empty;
                EndTimeText = string.Empty;
            }
        }

        public void InitializeAvailableShifts(ISet<string>? takenShifts)
        {
            AvailableShiftOptions.Clear();

            // Always allow clearing the schedule
            AvailableShiftOptions.Add("None");

            bool morningTaken = takenShifts != null && takenShifts.Contains("Morning");
            bool afternoonTaken = takenShifts != null && takenShifts.Contains("Afternoon");
            bool eveningTaken = takenShifts != null && takenShifts.Contains("Evening");

            if (!morningTaken)
                AvailableShiftOptions.Add("Morning");
            if (!afternoonTaken)
                AvailableShiftOptions.Add("Afternoon");
            if (!eveningTaken)
                AvailableShiftOptions.Add("Evening");
        }

        public bool CanEdit => IsCurrentMonth && !IsOnLeave;

        public bool IsWeekend => Date.DayOfWeek == DayOfWeek.Saturday || Date.DayOfWeek == DayOfWeek.Sunday;

        public string StatusLabel => IsOnLeave ? "On Leave" : string.Empty;

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}
