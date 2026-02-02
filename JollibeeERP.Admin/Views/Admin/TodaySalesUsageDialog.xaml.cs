using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class TodaySalesUsageDialog : Window
    {
        private readonly SalesService _salesService;
        private readonly InventoryService _inventoryService;
        private DateTime _selectedDate;

        public TodaySalesUsageDialog()
        {
            InitializeComponent();
            _salesService = ServiceProvider.GetSalesService();
            _inventoryService = ServiceProvider.GetInventoryService();
            Loaded += TodaySalesUsageDialog_Loaded;
        }

        private async void TodaySalesUsageDialog_Loaded(object sender, RoutedEventArgs e)
        {
            _selectedDate = DateTime.Today;
            DayPicker.SelectedDate = _selectedDate;
            DateText.Text = _selectedDate.ToString("MMMM dd, yyyy");
            await LoadDataAsync(_selectedDate);
        }

        private async Task LoadDataAsync(DateTime date)
        {
            try
            {
                var productSales = await _salesService.GetProductSalesForDateAsync(date);
                var ingredientUsage = await _inventoryService.GetIngredientUsageForDateAsync(date);

                ProductGrid.ItemsSource = new ObservableCollection<ProductSalesSummary>(productSales);
                IngredientGrid.ItemsSource = new ObservableCollection<IngredientUsageSummary>(ingredientUsage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading today's data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void DayPicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DayPicker.SelectedDate is DateTime selected)
            {
                _selectedDate = selected.Date;
                DateText.Text = _selectedDate.ToString("MMMM dd, yyyy");
                await LoadDataAsync(_selectedDate);
            }
        }

        private void ExportPDF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                var reportsDir = Path.Combine(documentsPath, "Reports");
                Directory.CreateDirectory(reportsDir);

                var filePath = Path.Combine(reportsDir, $"TodaySummary_{_selectedDate:yyyyMMdd}.txt");

                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    writer.WriteLine("Today's Sales & Ingredient Usage");
                    writer.WriteLine($"Date: {_selectedDate:MMMM dd, yyyy}");
                    writer.WriteLine();

                    writer.WriteLine("Products Sold:");
                    if (ProductGrid.ItemsSource is IEnumerable<ProductSalesSummary> products)
                    {
                        foreach (var p in products)
                        {
                            writer.WriteLine($"- {p.ItemName} ({p.Category}) - {p.QuantitySold} sold, {p.TotalSales:C2} total");
                        }
                    }

                    writer.WriteLine();
                    writer.WriteLine("Ingredient Usage:");
                    if (IngredientGrid.ItemsSource is IEnumerable<IngredientUsageSummary> ingredients)
                    {
                        foreach (var ing in ingredients)
                        {
                            writer.WriteLine($"- {ing.IngredientName}: {ing.QuantityUsed} {ing.Unit} used, {ing.CurrentStock} {ing.Unit} remaining");
                        }
                    }
                }

                MessageBox.Show(
                    $"Today's summary exported to text (for PDF) successfully!\n\nLocation: {filePath}",
                    "Export Successful",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting report: {ex.Message}", "Export Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                var reportsDir = Path.Combine(documentsPath, "Reports");
                Directory.CreateDirectory(reportsDir);

                var filePath = Path.Combine(reportsDir, $"TodaySummary_{_selectedDate:yyyyMMdd}.csv");

                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    writer.WriteLine("Today's Sales & Ingredient Usage");
                    writer.WriteLine($"Date,{_selectedDate:MMMM dd, yyyy}");
                    writer.WriteLine();

                    writer.WriteLine("Products Sold Today");
                    writer.WriteLine("Item,Category,Quantity Sold,Total Sales");
                    if (ProductGrid.ItemsSource is IEnumerable<ProductSalesSummary> products)
                    {
                        foreach (var p in products)
                        {
                            writer.WriteLine($"{EscapeCsv(p.ItemName)},{EscapeCsv(p.Category)},{p.QuantitySold},{p.TotalSales}");
                        }
                    }

                    writer.WriteLine();
                    writer.WriteLine("Ingredient Usage Today");
                    writer.WriteLine("Ingredient,Unit,Quantity Used,Current Stock");
                    if (IngredientGrid.ItemsSource is IEnumerable<IngredientUsageSummary> ingredients)
                    {
                        foreach (var ing in ingredients)
                        {
                            writer.WriteLine($"{EscapeCsv(ing.IngredientName)},{EscapeCsv(ing.Unit)},{ing.QuantityUsed},{ing.CurrentStock}");
                        }
                    }
                }

                MessageBox.Show(
                    $"Today's summary exported to Excel (CSV) successfully!\n\nLocation: {filePath}",
                    "Export Successful",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting report: {ex.Message}", "Export Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private static string EscapeCsv(string value)
        {
            value ??= string.Empty;
            if (value.Contains('"'))
            {
                value = value.Replace("\"", "\"\"");
            }

            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            {
                return $"\"{value}\"";
            }

            return value;
        }
    }
}
