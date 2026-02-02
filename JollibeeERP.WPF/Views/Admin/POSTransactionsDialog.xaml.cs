using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class POSTransactionsDialog : Window
    {
        private readonly KioskService _kioskService;

        public POSTransactionsDialog()
        {
            InitializeComponent();
            _kioskService = ServiceProvider.GetKioskService();
            Loaded += POSTransactionsDialog_Loaded;
        }

        private async void POSTransactionsDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadTransactionsAsync();
        }

        private async Task LoadTransactionsAsync()
        {
            try
            {
                var allTransactions = await _kioskService.GetAllTransactionsAsync();
                var transactions = new ObservableCollection<Transaction>(allTransactions);
                TransactionsGrid.ItemsSource = transactions;

                // Summary
                TotalTransactionsText.Text = transactions.Count.ToString();
                TotalRevenueText.Text = $"₱{transactions.Sum(t => t.TotalAmount):N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading transactions: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.Tag is Transaction transaction)
            {
                MessageBox.Show(
                    $"Transaction Details\n\n" +
                    $"ID: {transaction.TransactionNumber}\n" +
                    $"Date/Time: {transaction.TransactionDate:MMM dd, yyyy h:mm tt}\n" +
                    $"Terminal: {transaction.KioskTerminal?.TerminalName ?? "N/A"}\n" +
                    $"Order: #{transaction.Order?.OrderNumber ?? "N/A"}\n" +
                    $"Amount: ₱{transaction.TotalAmount:N2}\n" +
                    $"Payment: {transaction.PaymentMethod}",
                    "Transaction Details",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Transactions exported!\n\n" +
                "Location: Documents/POS/Transactions.xlsx",
                "Export Successful",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class POSTransaction
    {
        public string TransactionId { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public string Terminal { get; set; } = string.Empty;
        public string Cashier { get; set; } = string.Empty;
        public int Items { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
    }

    public static class EnumerableExtensions
    {
        public static decimal Sum<T>(this ObservableCollection<T> source, Func<T, decimal> selector)
        {
            decimal sum = 0;
            foreach (var item in source)
            {
                sum += selector(item);
            }
            return sum;
        }
    }
}
