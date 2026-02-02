using System.Windows;

namespace JollibeeERP.Views.Customer
{
    public partial class AboutJollibeeDialog : Window
    {
        public AboutJollibeeDialog()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}
