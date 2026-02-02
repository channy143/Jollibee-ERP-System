using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class DtrSummaryDialog : Window
    {
        private readonly int _employeeId;
        private readonly string _employeeName;
        private readonly DateTime _startDate;
        private readonly DateTime _endDate;
        private readonly EmployeeService _employeeService;
        private readonly ObservableCollection<DtrSummary> _rows = new ObservableCollection<DtrSummary>();

        public DtrSummaryDialog(int employeeId, string employeeName, DateTime startDate, DateTime endDate)
        {
            InitializeComponent();
            _employeeId = employeeId;
            _employeeName = employeeName;
            _startDate = startDate.Date;
            _endDate = endDate.Date;
            _employeeService = ServiceProvider.GetEmployeeService();
            Loaded += DtrSummaryDialog_Loaded;
        }

        private async void DtrSummaryDialog_Loaded(object sender, RoutedEventArgs e)
        {
            EmployeeNameText.Text = _employeeName;
            PeriodText.Text = $"{_startDate:MMM dd, yyyy} - {_endDate:MMM dd, yyyy}";
            await LoadDtrAsync();
        }

        private async Task LoadDtrAsync()
        {
            try
            {
                var summary = await _employeeService.GetDtrSummaryAsync(_employeeId, _startDate, _endDate);
                _rows.Clear();

                decimal totalHours = 0m;
                int totalLate = 0;
                int totalUndertime = 0;
                decimal totalOvertime = 0m;
                int absences = 0;
                decimal totalTimeBasedDeduction = 0m;
                decimal totalAbsenceDeduction = 0m;

                foreach (var row in summary)
                {
                    _rows.Add(row);
                    totalHours += row.HoursWorked;
                    totalLate += row.LateMinutes;
                    totalUndertime += row.UndertimeMinutes;
                    totalOvertime += row.OvertimeHours;
                    if (row.IsAbsent)
                        absences++;

                    totalTimeBasedDeduction += row.DailyTimeBasedDeduction;
                    totalAbsenceDeduction += row.DailyAbsenceDeduction;
                }

                DtrGrid.ItemsSource = _rows;

                TotalHoursText.Text = totalHours.ToString("F2");
                TotalLateText.Text = totalLate.ToString();
                TotalUndertimeText.Text = totalUndertime.ToString();
                TotalOvertimeText.Text = totalOvertime.ToString("F2");
                TotalAbsencesText.Text = absences.ToString();
                TotalTimeBasedDeductionText.Text = $"₱{totalTimeBasedDeduction:N2}";
                TotalAbsenceDeductionText.Text = $"₱{totalAbsenceDeduction:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading DTR summary: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportCsv_Click(object sender, RoutedEventArgs e)
        {
            if (_rows.Count == 0)
            {
                MessageBox.Show("No DTR data to export.", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                FileName = $"DTR_{_employeeName.Replace(' ', '_')}_{_startDate:yyyyMMdd}_{_endDate:yyyyMMdd}.csv"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    using (var writer = new StreamWriter(dialog.FileName))
                    {
                        writer.WriteLine("Date,Scheduled In,Scheduled Out,Time In,Time Out,Hours Worked,Late (min),Undertime (min),Overtime (hrs),Status,Is Absent");

                        foreach (var row in _rows)
                        {
                            var fields = new[]
                            {
                                row.Date.ToString("yyyy-MM-dd"),
                                row.ScheduledIn?.ToString(@"hh\:mm") ?? string.Empty,
                                row.ScheduledOut?.ToString(@"hh\:mm") ?? string.Empty,
                                row.TimeIn?.ToString(@"hh\:mm") ?? string.Empty,
                                row.TimeOut?.ToString(@"hh\:mm") ?? string.Empty,
                                row.HoursWorked.ToString("F2"),
                                row.LateMinutes.ToString(),
                                row.UndertimeMinutes.ToString(),
                                row.OvertimeHours.ToString("F2"),
                                row.Status,
                                row.IsAbsent ? "Yes" : "No"
                            };

                            var line = string.Join(",", fields.Select(CsvEscape));
                            writer.WriteLine(line);
                        }
                    }

                    MessageBox.Show("DTR summary exported successfully.", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting CSV: {ex.Message}", "Export Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private static string CsvEscape(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
