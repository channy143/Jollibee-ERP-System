using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Staff
{
    public partial class RequestLeaveDialog : Window
    {
        private readonly LeaveService _leaveService;
        private readonly int _employeeId;
        private LeaveBalance? _currentBalance;

        public RequestLeaveDialog(int employeeId)
        {
            InitializeComponent();
            _employeeId = employeeId;
            _leaveService = ServiceProvider.GetLeaveService();
            
            Loaded += RequestLeaveDialog_Loaded;
        }

        private async void RequestLeaveDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadLeaveBalanceAsync();
            
            // Set minimum date to today
            StartDatePicker.DisplayDateStart = DateTime.Today;
            EndDatePicker.DisplayDateStart = DateTime.Today;
        }

        private async Task LoadLeaveBalanceAsync()
        {
            try
            {
                _currentBalance = await _leaveService.GetLeaveBalanceAsync(_employeeId, DateTime.Now.Year);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading leave balance: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LeaveType_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            UpdateAvailableBalance();
            ValidateForm();
        }

        private void UpdateAvailableBalance()
        {
            if (_currentBalance == null || LeaveTypeComboBox.SelectedItem == null)
            {
                AvailableBalanceText.Text = "--";
                return;
            }

            var selectedItem = (System.Windows.Controls.ComboBoxItem)LeaveTypeComboBox.SelectedItem;
            var leaveType = selectedItem.Tag?.ToString() ?? "";

            decimal remaining = leaveType switch
            {
                "sick" => _currentBalance.SickLeaveRemaining,
                "vacation" => _currentBalance.VacationLeaveRemaining,
                "emergency" => _currentBalance.EmergencyLeaveRemaining,
                "personal" => _currentBalance.PersonalLeaveRemaining,
                _ => 0
            };

            AvailableBalanceText.Text = $"{remaining} days";
        }

        private void DatePicker_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            CalculateDays();
            ValidateForm();
        }

        private void CalculateDays()
        {
            if (StartDatePicker.SelectedDate.HasValue && EndDatePicker.SelectedDate.HasValue)
            {
                var startDate = StartDatePicker.SelectedDate.Value;
                var endDate = EndDatePicker.SelectedDate.Value;

                if (endDate >= startDate)
                {
                    var days = (endDate - startDate).Days + 1;
                    DaysCountText.Text = days.ToString();
                }
                else
                {
                    DaysCountText.Text = "0";
                }
            }
            else
            {
                DaysCountText.Text = "0";
            }
        }

        private bool ValidateForm()
        {
            ValidationMessageText.Visibility = Visibility.Collapsed;
            ValidationMessageText.Text = "";

            // Check leave type
            if (LeaveTypeComboBox.SelectedItem == null)
            {
                ShowValidationError("Please select a leave type.");
                return false;
            }

            // Check dates
            if (!StartDatePicker.SelectedDate.HasValue || !EndDatePicker.SelectedDate.HasValue)
            {
                ShowValidationError("Please select both start and end dates.");
                return false;
            }

            var startDate = StartDatePicker.SelectedDate.Value;
            var endDate = EndDatePicker.SelectedDate.Value;

            // Check date range
            if (endDate < startDate)
            {
                ShowValidationError("End date must be after or equal to start date.");
                return false;
            }

            // Check past dates
            if (startDate < DateTime.Today)
            {
                ShowValidationError("Cannot request leave for past dates.");
                return false;
            }

            // Check reason
            if (string.IsNullOrWhiteSpace(ReasonTextBox.Text))
            {
                ShowValidationError("Please provide a reason for your leave request.");
                return false;
            }

            // Check balance
            var days = int.Parse(DaysCountText.Text);
            if (_currentBalance != null)
            {
                var selectedItem = (System.Windows.Controls.ComboBoxItem)LeaveTypeComboBox.SelectedItem;
                var leaveType = selectedItem.Tag?.ToString() ?? "";

                decimal remaining = leaveType switch
                {
                    "sick" => _currentBalance.SickLeaveRemaining,
                    "vacation" => _currentBalance.VacationLeaveRemaining,
                    "emergency" => _currentBalance.EmergencyLeaveRemaining,
                    "personal" => _currentBalance.PersonalLeaveRemaining,
                    _ => 0
                };

                if (days > remaining)
                {
                    ShowValidationError($"Insufficient leave balance. You have {remaining} days available.");
                    return false;
                }
            }

            return true;
        }

        private void ShowValidationError(string message)
        {
            ValidationMessageText.Text = message;
            ValidationMessageText.Visibility = Visibility.Visible;
        }

        private void BrowseAttachment_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "All Files (*.*)|*.*|PDF Files (*.pdf)|*.pdf|Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",
                Title = "Select Attachment"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                AttachmentPathTextBox.Text = openFileDialog.FileName;
            }
        }

        private async void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            try
            {
                var selectedItem = (System.Windows.Controls.ComboBoxItem)LeaveTypeComboBox.SelectedItem;
                var leaveType = selectedItem.Tag?.ToString() ?? "";

                var leaveRequest = new LeaveRequest
                {
                    EmployeeId = _employeeId,
                    LeaveType = leaveType,
                    StartDate = StartDatePicker.SelectedDate!.Value,
                    EndDate = EndDatePicker.SelectedDate!.Value,
                    DaysCount = decimal.Parse(DaysCountText.Text),
                    Reason = ReasonTextBox.Text.Trim(),
                    AttachmentPath = string.IsNullOrWhiteSpace(AttachmentPathTextBox.Text) 
                        ? null 
                        : AttachmentPathTextBox.Text,
                    Status = "pending"
                };

                var result = await _leaveService.SubmitLeaveRequestAsync(leaveRequest);

                if (result.Success)
                {
                    MessageBox.Show(
                        "Your leave request has been submitted successfully!\n\n" +
                        "You will be notified once it has been reviewed by your manager.",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    
                    DialogResult = true;
                    Close();
                }
                else
                {
                    ShowValidationError(result.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting leave request: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
