using System;
using System.Collections.Generic;
using System.Windows;

namespace JollibeeERP.Views.Customer
{
    public partial class ReceiptWindow : Window
    {
        public ReceiptWindow(string orderNumber, List<ReceiptItem> items, decimal subtotal, decimal tax, decimal total, decimal amountPaid, string paymentMethod)
        {
            InitializeComponent();
            
            // Set order details
            OrderNumberText.Text = orderNumber;
            DateTimeText.Text = DateTime.Now.ToString("MMM dd, yyyy h:mm tt");
            PaymentMethodText.Text = paymentMethod;
            BarcodeText.Text = $"*{orderNumber}*";
            
            // Set items
            OrderItemsControl.ItemsSource = items;
            
            // Set totals
            SubtotalText.Text = $"₱{subtotal:F2}";
            TaxText.Text = $"₱{tax:F2}";
            TotalText.Text = $"₱{total:F2}";
            AmountPaidText.Text = $"₱{amountPaid:F2}";
            
            decimal change = amountPaid - total;
            ChangeText.Text = $"₱{change:F2}";
        }

        private void PrintReceipt_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "🖨️ Print Receipt\n\n" +
                "Receipt has been sent to the printer.\n\n" +
                "Please collect your printed receipt from the printer.",
                "Print Receipt",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void EmailReceipt_Click(object sender, RoutedEventArgs e)
        {
            var emailDialog = new EmailReceiptDialog();
            if (emailDialog.ShowDialog() == true)
            {
                var email = emailDialog.EmailAddress;
                MessageBox.Show(
                    $"📧 Email Sent!\n\n" +
                    $"Receipt has been sent to:\n{email}\n\n" +
                    $"Please check your inbox.",
                    "Email Receipt",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void DoneButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    public class ReceiptItem
    {
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total => Price * Quantity;
    }

    // Simple email dialog
    public class EmailReceiptDialog : Window
    {
        private System.Windows.Controls.TextBox emailTextBox;
        public string EmailAddress { get; private set; } = string.Empty;

        public EmailReceiptDialog()
        {
            Title = "Email Receipt";
            Width = 400;
            Height = 200;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;

            var grid = new System.Windows.Controls.Grid();
            grid.Margin = new Thickness(20);

            var stackPanel = new System.Windows.Controls.StackPanel();
            
            var label = new System.Windows.Controls.TextBlock
            {
                Text = "Enter email address:",
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 10)
            };
            
            emailTextBox = new System.Windows.Controls.TextBox
            {
                FontSize = 14,
                Padding = new Thickness(10),
                Margin = new Thickness(0, 0, 0, 20)
            };
            
            var buttonPanel = new System.Windows.Controls.StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            
            var sendButton = new System.Windows.Controls.Button
            {
                Content = "Send",
                Width = 80,
                Height = 35,
                Margin = new Thickness(0, 0, 10, 0),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            sendButton.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(emailTextBox.Text))
                {
                    MessageBox.Show("Please enter an email address.", "Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                EmailAddress = emailTextBox.Text;
                DialogResult = true;
                Close();
            };
            
            var cancelButton = new System.Windows.Controls.Button
            {
                Content = "Cancel",
                Width = 80,
                Height = 35,
                Cursor = System.Windows.Input.Cursors.Hand
            };
            cancelButton.Click += (s, e) =>
            {
                DialogResult = false;
                Close();
            };
            
            buttonPanel.Children.Add(sendButton);
            buttonPanel.Children.Add(cancelButton);
            
            stackPanel.Children.Add(label);
            stackPanel.Children.Add(emailTextBox);
            stackPanel.Children.Add(buttonPanel);
            
            grid.Children.Add(stackPanel);
            Content = grid;
        }
    }
}
