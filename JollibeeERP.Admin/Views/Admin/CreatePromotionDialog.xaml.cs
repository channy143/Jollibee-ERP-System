using System;
using System.Windows;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class CreatePromotionDialog : Window
    {
        private readonly CustomerService _customerService;

        public CreatePromotionDialog()
        {
            InitializeComponent();
            _customerService = ServiceProvider.GetCustomerService();
            StartDatePicker.SelectedDate = DateTime.Now;
            EndDatePicker.SelectedDate = DateTime.Now.AddDays(30);
        }

        private async void Create_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PromoNameTextBox.Text))
            {
                MessageBox.Show("Please enter a promotion name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var promotion = new Promotion
                {
                    PromotionCode = $"PROMO{DateTime.Now:yyyyMMddHHmmss}",
                    Name = PromoNameTextBox.Text,
                    Description = DescriptionTextBox.Text,
                    DiscountType = (DiscountTypeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "percentage",
                    DiscountValue = decimal.TryParse(DiscountValueTextBox.Text, out var discount) ? discount : 0,
                    StartDate = StartDatePicker.SelectedDate ?? DateTime.Now,
                    EndDate = EndDatePicker.SelectedDate ?? DateTime.Now.AddDays(30),
                    Status = "active"
                };

                var result = await _customerService.CreatePromotionAsync(promotion);
                if (result.Success)
                {
                    MessageBox.Show(
                        $"Promotion '{PromoNameTextBox.Text}' created successfully!\n\n" +
                        "The promotion is now active and visible to customers.",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating promotion: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
