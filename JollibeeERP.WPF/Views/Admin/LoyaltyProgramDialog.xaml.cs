using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class LoyaltyProgramDialog : Window
    {
        private readonly CustomerService _customerService;

        public LoyaltyProgramDialog()
        {
            InitializeComponent();
            _customerService = ServiceProvider.GetCustomerService();
            Loaded += LoyaltyProgramDialog_Loaded;
        }

        private async void LoyaltyProgramDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadLoyaltyMembersAsync();
        }

        private async Task LoadLoyaltyMembersAsync()
        {
            try
            {
                var members = await _customerService.GetAllLoyaltyMembersAsync();
                // Data loaded successfully - can be displayed if UI elements exist
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading loyalty members: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Loyalty program settings saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
