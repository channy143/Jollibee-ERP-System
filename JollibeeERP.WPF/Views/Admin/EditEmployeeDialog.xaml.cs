using System.Windows;
using JollibeeERP.Models;

namespace JollibeeERP.Views.Admin
{
    public partial class EditEmployeeDialog : Window
    {
        public string FullName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        public EditEmployeeDialog(Employee employee)
        {
            InitializeComponent();
            
            // Populate with existing data
            EmployeeIdTextBox.Text = employee.EmployeeCode;
            EmployeeIdTextBox.IsReadOnly = true;
            FullNameTextBox.Text = employee.FullName;
            PositionTextBox.Text = employee.Position;
            DepartmentTextBox.Text = employee.Department;
            ContactTextBox.Text = employee.Contact;
            StatusComboBox.SelectedIndex = employee.Status == "Active" ? 0 : 1;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
                return;

            FullName = FullNameTextBox.Text;
            Position = PositionTextBox.Text;
            Department = DepartmentTextBox.Text;
            Contact = ContactTextBox.Text;
            Status = (StatusComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Active";

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                MessageBox.Show("Please enter employee name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(PositionTextBox.Text))
            {
                MessageBox.Show("Please enter position.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }
    }
}
