using System;
using System.Windows;
using JollibeeERP.Models;

namespace JollibeeERP.Views.Admin
{
    public partial class ViewEmployeeDialog : Window
    {
        public ViewEmployeeDialog(Employee employee)
        {
            InitializeComponent();
            LoadEmployeeDetails(employee);
        }

        private void LoadEmployeeDetails(Employee employee)
        {
            // Basic Info
            EmployeeIdText.Text = employee.EmployeeCode;
            FullNameText.Text = employee.FullName;
            PositionText.Text = employee.Position;
            DepartmentText.Text = employee.Department;
            ContactText.Text = employee.Contact;
            StatusText.Text = employee.Status;
            StatusBorder.Background = employee.StatusColor;

            // Additional sample data
            EmailText.Text = $"{employee.FullName.Replace(" ", ".").ToLower()}@jollibee.com";
            HireDateText.Text = DateTime.Now.AddYears(-2).ToString("MMMM dd, yyyy");
            SalaryText.Text = "₱25,000.00";
            
            // Performance metrics (sample)
            AttendanceText.Text = "95%";
            PerformanceText.Text = "Excellent";
            TasksCompletedText.Text = "248";
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Edit functionality would open the Edit Employee dialog.", "Edit", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
    }
}
