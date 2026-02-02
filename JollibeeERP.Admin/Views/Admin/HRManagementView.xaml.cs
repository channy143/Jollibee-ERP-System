using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class HRManagementView : Page
    {
        private readonly EmployeeService _employeeService;
        private ObservableCollection<Employee> employees;

        public HRManagementView()
        {
            InitializeComponent();
            _employeeService = ServiceProvider.GetEmployeeService();
            employees = new ObservableCollection<Employee>();
            Loaded += HRManagementView_Loaded;
        }

        private async void HRManagementView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadEmployeesAsync();
        }

        private async Task LoadEmployeesAsync()
        {
            try
            {
                var empList = await _employeeService.GetAllEmployeesAsync();
                employees.Clear();
                foreach (var emp in empList)
                {
                    employees.Add(emp);
                }

                EmployeeDataGrid.ItemsSource = employees;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading employees: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
                    MessageBox.Show($"Employee {dialog.FullName} and user account have been added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void EditEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Employee emp)
            {
                var dialog = new EditEmployeeDialog(emp);
                if (dialog.ShowDialog() == true)
                {
                    emp.FirstName = dialog.FullName.Split(' ')[0];
                    emp.LastName = dialog.FullName.Contains(' ') ? dialog.FullName.Substring(dialog.FullName.IndexOf(' ') + 1) : "";
                    emp.Position = dialog.Position;
                    emp.Department = dialog.Department;
                    emp.Phone = dialog.Contact;
                    emp.Status = dialog.Status.ToLower();
                    
                    var result = await _employeeService.UpdateEmployeeAsync(emp);
                    if (result.Success)
                    {
                        await LoadEmployeesAsync();
                        MessageBox.Show("Employee updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ViewEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Employee emp)
            {
                var dialog = new ViewEmployeeDialog(emp);
                dialog.ShowDialog();
            }
        }
    }
}
