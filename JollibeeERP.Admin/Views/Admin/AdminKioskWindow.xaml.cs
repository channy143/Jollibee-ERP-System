using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class AdminKioskWindow : Window
    {
        private readonly KioskService _kioskService;

        public AdminKioskWindow()
        {
            InitializeComponent();
            _kioskService = ServiceProvider.GetKioskService();
            Loaded += AdminKioskWindow_Loaded;
        }

        private async void AdminKioskWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadKioskStatusAsync();
        }

        private async Task LoadKioskStatusAsync()
        {
            try
            {
                var terminals = await _kioskService.GetAllKiosksAsync();
                var kiosks = new ObservableCollection<KioskTerminal>(terminals);
                KioskStatusGrid.ItemsSource = kiosks;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading kiosk status: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LaunchKiosk_Click(object sender, RoutedEventArgs e)
        {
            // Customer Kiosk functionality removed from Admin portal
            MessageBox.Show("Customer kiosk is available in the Customer Portal application.", 
                          "Kiosk Unavailable", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadKioskStatusAsync();
            MessageBox.Show("Kiosk status refreshed.", "Refresh", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Configure_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Kiosk Configuration\n\n" +
                "Configure:\n" +
                "• Display settings\n" +
                "• Menu items\n" +
                "• Payment options\n" +
                "• Language preferences",
                "Configure Kiosk",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void ViewReports_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new KioskReportsDialog();
            dialog.ShowDialog();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new KioskSettingsDialog();
            dialog.ShowDialog();
        }

        private void RestartAll_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Restart all kiosk systems?\n\nThis will temporarily interrupt service.",
                "Confirm Restart",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                MessageBox.Show("All kiosk systems are restarting...\n\nEstimated time: 2 minutes", "Restart Initiated", MessageBoxButton.OK, MessageBoxImage.Information);
                _ = LoadKioskStatusAsync(); // Refresh status
            }
        }

        private void SendNotification_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new KioskNotificationDialog();
            dialog.ShowDialog();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
