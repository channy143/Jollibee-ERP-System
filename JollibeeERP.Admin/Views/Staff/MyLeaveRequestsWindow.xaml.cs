using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using JollibeeERP.Models;
using JollibeeERP.Services;
using JollibeeERP.Views.Admin;

namespace JollibeeERP.Views.Staff
{
    public partial class MyLeaveRequestsWindow : Window
    {
        private readonly LeaveService _leaveService;
        private readonly EmployeeService _employeeService;
        private readonly int _employeeId;
        private ObservableCollection<LeaveRequest> _allLeaveRequests;
        private ObservableCollection<LeaveRequest> _filteredLeaveRequests;

        public MyLeaveRequestsWindow(int employeeId)
        {
            InitializeComponent();
            _leaveService = ServiceProvider.GetLeaveService();
            _employeeService = ServiceProvider.GetEmployeeService();
            _employeeId = employeeId;
            _allLeaveRequests = new ObservableCollection<LeaveRequest>();
            _filteredLeaveRequests = new ObservableCollection<LeaveRequest>();

            Loaded += MyLeaveRequestsWindow_Loaded;
        }

        private async void MyLeaveRequestsWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadEmployeeInfoAsync();
            await LoadLeaveRequestsAsync();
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

        private async Task LoadLeaveRequestsAsync()
        {
            try
            {
                var leaveRequests = await _leaveService.GetLeaveRequestsAsync(_employeeId);

                _allLeaveRequests.Clear();
                foreach (var request in leaveRequests.OrderByDescending(r => r.CreatedAt))
                {
                    _allLeaveRequests.Add(request);
                }

                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading leave requests: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilter()
        {
            var selectedStatus = ((ComboBoxItem)StatusFilterComboBox.SelectedItem)?.Content?.ToString()?.ToLower();

            _filteredLeaveRequests.Clear();

            var filtered = selectedStatus == "all"
                ? _allLeaveRequests
                : _allLeaveRequests.Where(r => r.Status.ToLower() == selectedStatus);

            foreach (var request in filtered)
            {
                _filteredLeaveRequests.Add(request);
            }

            LeaveRequestsDataGrid.ItemsSource = _filteredLeaveRequests;
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            var pendingCount = _allLeaveRequests.Count(r => r.Status == "pending");
            var approvedCount = _allLeaveRequests.Count(r => r.Status == "approved");
            var rejectedCount = _allLeaveRequests.Count(r => r.Status == "rejected");

            PendingCountText.Text = pendingCount.ToString();
            ApprovedCountText.Text = approvedCount.ToString();
            RejectedCountText.Text = rejectedCount.ToString();
            RecordCountText.Text = $"Showing {_filteredLeaveRequests.Count} of {_allLeaveRequests.Count} record(s)";
        }

        private void StatusFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (_allLeaveRequests != null)
            {
                ApplyFilter();
            }
        }

        private void NewRequest_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new RequestLeaveDialog(_employeeId);
            if (dialog.ShowDialog() == true)
            {
                // Reload leave requests after new request is submitted
                _ = LoadLeaveRequestsAsync();
            }
        }

        private void LeaveRequestsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LeaveRequestsDataGrid.SelectedItem is LeaveRequest selectedRequest)
            {
                var dialog = new LeaveRequestDetailsDialog(selectedRequest);
                dialog.ShowDialog();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
