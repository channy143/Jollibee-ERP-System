using System.Windows;
using JollibeeERP.Models;

namespace JollibeeERP.Views.Admin
{
    public partial class LeaveRequestDetailsDialog : Window
    {
        public LeaveRequestDetailsDialog(LeaveRequest leaveRequest)
        {
            InitializeComponent();
            LoadLeaveRequestDetails(leaveRequest);
        }

        private void LoadLeaveRequestDetails(LeaveRequest leaveRequest)
        {
            // Employee Information
            EmployeeNameText.Text = leaveRequest.EmployeeName;
            PositionText.Text = leaveRequest.Employee?.Position ?? "N/A";
            DepartmentText.Text = leaveRequest.Employee?.Department ?? "N/A";

            // Leave Details
            LeaveTypeText.Text = leaveRequest.LeaveTypeDisplay;
            StartDateText.Text = leaveRequest.StartDate.ToString("MMMM dd, yyyy");
            EndDateText.Text = leaveRequest.EndDate.ToString("MMMM dd, yyyy");
            DurationText.Text = $"{leaveRequest.DaysCount} day(s)";
            StatusText.Text = leaveRequest.StatusDisplay;
            StatusBorder.Background = leaveRequest.StatusColor;
            SubmittedText.Text = leaveRequest.CreatedAt.ToString("MMMM dd, yyyy hh:mm tt");

            // Reason
            ReasonText.Text = leaveRequest.Reason;

            // Review Information (if reviewed)
            if (leaveRequest.Status != "pending" && leaveRequest.ReviewedAt.HasValue)
            {
                ReviewSection.Visibility = Visibility.Visible;
                ReviewerText.Text = $"Reviewed by: {leaveRequest.Reviewer?.FullName ?? "System"}";
                ReviewDateText.Text = $"Review Date: {leaveRequest.ReviewedAt.Value:MMMM dd, yyyy hh:mm tt}";
                ReviewNotesText.Text = $"Notes: {leaveRequest.ReviewNotes ?? "No notes provided"}";
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
