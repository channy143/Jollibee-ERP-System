using System;
using System.Windows;
using System.Windows.Controls;

namespace JollibeeERP.Views.Admin
{
    public partial class AddEmployeeDialog : Window
    {
        public string EmployeeId { get; private set; } = string.Empty;
        public string FullName { get; private set; } = string.Empty;
        public string Position { get; private set; } = string.Empty;
        public string Department { get; private set; } = string.Empty;
        public string Contact { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Address { get; private set; } = string.Empty;
        public DateTime HireDate { get; private set; }
        public decimal Salary { get; private set; }
        public string Username { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
        public string Role { get; private set; } = "staff";

        public AddEmployeeDialog()
        {
            InitializeComponent();
            PositionComboBox.SelectedIndex = 0;
            DepartmentComboBox.SelectedIndex = 0;
            HireDatePicker.SelectedDate = DateTime.Now;
        }

        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(EmployeeIdTextBox.Text))
            {
                MessageBox.Show("Please enter an employee ID.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                MessageBox.Show("Please enter the employee's full name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(ContactTextBox.Text))
            {
                MessageBox.Show("Please enter a contact number.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(SalaryTextBox.Text, out decimal salary) || salary < 0)
            {
                MessageBox.Show("Please enter a valid salary amount.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                MessageBox.Show("Please enter a username for the employee.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Please enter a password for the employee.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Password and confirmation do not match.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedRoleItem = RoleComboBox.SelectedItem as ComboBoxItem;
            var role = selectedRoleItem?.Content?.ToString() ?? "staff";

            // Set properties
            EmployeeId = EmployeeIdTextBox.Text;
            FullName = FullNameTextBox.Text;
            Position = (PositionComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Crew";
            Department = (DepartmentComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Service";
            Contact = ContactTextBox.Text;
            Email = EmailTextBox.Text;
            Address = AddressTextBox.Text;
            HireDate = HireDatePicker.SelectedDate ?? DateTime.Now;
            Salary = salary;
            Username = UsernameTextBox.Text.Trim();
            Password = PasswordBox.Password;
            Role = role.ToLower();

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
