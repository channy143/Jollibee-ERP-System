using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Staff
{
    public partial class MyScheduleWindow : Window
    {
        private readonly EmployeeService _employeeService;
        private readonly int _employeeId;
        private ObservableCollection<ScheduleDisplayItem> _schedules;

        public MyScheduleWindow(int employeeId)
        {
            InitializeComponent();
            _employeeId = employeeId;
            _employeeService = ServiceProvider.GetEmployeeService();
            _schedules = new ObservableCollection<ScheduleDisplayItem>();

            // Set default date range (current week)
            StartDateFilter.SelectedDate = DateTime.Today;
            EndDateFilter.SelectedDate = DateTime.Today.AddDays(14);

            Loaded += MyScheduleWindow_Loaded;
        }

        private async void MyScheduleWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadSchedulesAsync();
        }

        private async Task LoadSchedulesAsync()
        {
            try
            {
                if (!StartDateFilter.SelectedDate.HasValue || !EndDateFilter.SelectedDate.HasValue)
                {
                    return;
                }

                var startDate = StartDateFilter.SelectedDate.Value;
                var endDate = EndDateFilter.SelectedDate.Value;

                var schedules = await _employeeService.GetSchedulesByEmployeeAsync(_employeeId, startDate, endDate);

                _schedules.Clear();
                foreach (var schedule in schedules.OrderBy(s => s.Date))
                {
                    var displayItem = new ScheduleDisplayItem
                    {
                        Date = schedule.Date,
                        ShiftStart = schedule.ShiftStart,
                        ShiftEnd = schedule.ShiftEnd,
                        Branch = schedule.Branch ?? "Main Branch",
                        Role = schedule.Role ?? "Staff",
                        Notes = schedule.Notes ?? "",
                        StatusText = GetStatusText(schedule.Date),
                        StatusColor = GetStatusColor(schedule.Date)
                    };
                    _schedules.Add(displayItem);
                }

                ScheduleDataGrid.ItemsSource = _schedules;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading schedules: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetStatusText(DateTime date)
        {
            if (date.Date < DateTime.Today)
                return "Past";
            else if (date.Date == DateTime.Today)
                return "Today";
            else if (date.Date == DateTime.Today.AddDays(1))
                return "Tomorrow";
            else
                return "Upcoming";
        }

        private Brush GetStatusColor(DateTime date)
        {
            if (date.Date < DateTime.Today)
                return new SolidColorBrush(Color.FromRgb(158, 158, 158)); // Gray
            else if (date.Date == DateTime.Today)
                return new SolidColorBrush(Color.FromRgb(76, 175, 80)); // Green
            else if (date.Date == DateTime.Today.AddDays(1))
                return new SolidColorBrush(Color.FromRgb(255, 193, 7)); // Amber
            else
                return new SolidColorBrush(Color.FromRgb(33, 150, 243)); // Blue
        }

        private async void DateFilter_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                await LoadSchedulesAsync();
            }
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadSchedulesAsync();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class ScheduleDisplayItem
    {
        public DateTime Date { get; set; }
        public TimeSpan ShiftStart { get; set; }
        public TimeSpan ShiftEnd { get; set; }
        public string Branch { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string StatusText { get; set; } = string.Empty;
        public Brush StatusColor { get; set; } = Brushes.Gray;
    }
}
