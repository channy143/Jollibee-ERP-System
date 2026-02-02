using System.Windows;

namespace JollibeeERP.Views.Admin
{
    public partial class RejectLeaveDialog : Window
    {
        public string RejectionReason { get; private set; } = string.Empty;

        public RejectLeaveDialog()
        {
            InitializeComponent();
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReasonTextBox.Text))
            {
                MessageBox.Show("Please provide a reason for rejection.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            RejectionReason = ReasonTextBox.Text;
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
