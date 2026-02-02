using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class SalesReportDialog : Window
    {
        private readonly SalesService _salesService;
        private readonly DateTime _reportDate;

        public SalesReportDialog(string reportType, DateTime reportDate)
        {
            InitializeComponent();
            _salesService = ServiceProvider.GetSalesService();
            _reportDate = reportDate;
            ReportTitleText.Text = reportType;
            ReportDateText.Text = reportDate.ToString("MMMM dd, yyyy");
            Loaded += SalesReportDialog_Loaded;
        }

        private async void SalesReportDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadReportDataAsync();
        }

        private async Task LoadReportDataAsync()
        {
            try
            {
                var startDate = _reportDate.Date;
                var endDate = _reportDate.Date.AddDays(1);
                var report = await _salesService.GetSalesReportAsync(startDate, endDate);

                TotalSalesText.Text = $"₱{report["TotalSales"]:N2}";
                TotalOrdersText.Text = report["TotalOrders"].ToString();
                TotalOrdersText.Text = report["TotalOrders"].ToString();
                var avgOrder = (decimal)report["AverageOrderValue"];
                AvgOrderText.Text = $"₱{avgOrder:N2}";

                // Category breakdown
                if (report["CategoryBreakdown"] is System.Collections.IEnumerable categoryData)
                {
                    var categories = new ObservableCollection<CategorySalesData>();
                    foreach (var item in categoryData)
                    {
                        var props = item.GetType().GetProperties();
                        var category = props.FirstOrDefault(p => p.Name == "Category")?.GetValue(item)?.ToString() ?? "";
                        var sales = Convert.ToDecimal(props.FirstOrDefault(p => p.Name == "Sales")?.GetValue(item) ?? 0);
                        var orders = Convert.ToInt32(props.FirstOrDefault(p => p.Name == "Orders")?.GetValue(item) ?? 0);
                        var totalSales = (decimal)report["TotalSales"];
                        var percentage = totalSales > 0 ? (sales / totalSales * 100) : 0;

                        categories.Add(new CategorySalesData
                        {
                            Category = category,
                            ItemsSold = orders,
                            Revenue = sales,
                            Percentage = percentage
                        });
                    }
                    CategorySalesGrid.ItemsSource = categories;
                }

                // Top selling items
                if (report["TopSellingItems"] is System.Collections.IEnumerable topData)
                {
                    var topItems = new ObservableCollection<TopSellingItem>();
                    int rank = 1;
                    foreach (var item in topData)
                    {
                        var props = item.GetType().GetProperties();
                        var itemName = props.FirstOrDefault(p => p.Name == "ItemName")?.GetValue(item)?.ToString() ?? "";
                        var quantity = Convert.ToInt32(props.FirstOrDefault(p => p.Name == "Quantity")?.GetValue(item) ?? 0);
                        var revenue = Convert.ToDecimal(props.FirstOrDefault(p => p.Name == "Revenue")?.GetValue(item) ?? 0);

                        topItems.Add(new TopSellingItem
                        {
                            Rank = rank++,
                            ItemName = itemName,
                            QuantitySold = quantity,
                            Revenue = revenue
                        });
                    }
                    TopItemsGrid.ItemsSource = topItems;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sales report: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportPDF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                var reportsDir = Path.Combine(documentsPath, "Reports");
                Directory.CreateDirectory(reportsDir);

                var filePath = Path.Combine(reportsDir, $"SalesReport_{_reportDate:yyyyMMdd}.txt");

                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    writer.WriteLine("Sales Report");
                    writer.WriteLine($"Type: {ReportTitleText.Text}");
                    writer.WriteLine($"Date: {_reportDate:MMMM dd, yyyy}");
                    writer.WriteLine();

                    writer.WriteLine($"Total Sales: {TotalSalesText.Text}");
                    writer.WriteLine($"Total Orders: {TotalOrdersText.Text}");
                    writer.WriteLine($"Average Order Value: {AvgOrderText.Text}");
                    writer.WriteLine();

                    writer.WriteLine("Sales by Category:");
                    if (CategorySalesGrid.ItemsSource is IEnumerable<CategorySalesData> categories)
                    {
                        foreach (var c in categories)
                        {
                            writer.WriteLine($"- {c.Category}: {c.ItemsSold} items, {c.Revenue:C2} ({c.Percentage:F1}% of total)");
                        }
                    }

                    writer.WriteLine();
                    writer.WriteLine("Top Selling Items:");
                    if (TopItemsGrid.ItemsSource is IEnumerable<TopSellingItem> topItems)
                    {
                        foreach (var item in topItems)
                        {
                            writer.WriteLine($"{item.Rank}. {item.ItemName} - {item.QuantitySold} sold, {item.Revenue:C2} revenue");
                        }
                    }
                }

                MessageBox.Show(
                    $"Sales report exported to text (for PDF) successfully!\n\nLocation: {filePath}",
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

                var filePath = Path.Combine(reportsDir, $"SalesReport_{_reportDate:yyyyMMdd}.csv");

                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    writer.WriteLine("Sales Report");
                    writer.WriteLine($"Type,{CsvExportHelper.EscapeCsv(ReportTitleText.Text)}");
                    writer.WriteLine($"Date,{_reportDate:MMMM dd, yyyy}");
                    writer.WriteLine();

                    writer.WriteLine("Summary");
                    writer.WriteLine($"Total Sales,{TotalSalesText.Text}");
                    writer.WriteLine($"Total Orders,{TotalOrdersText.Text}");
                    writer.WriteLine($"Average Order Value,{AvgOrderText.Text}");
                    writer.WriteLine();

                    writer.WriteLine("Sales by Category");
                    writer.WriteLine("Category,Items Sold,Revenue,Percentage");
                    if (CategorySalesGrid.ItemsSource is IEnumerable<CategorySalesData> categories)
                    {
                        foreach (var c in categories)
                        {
                            writer.WriteLine($"{CsvExportHelper.EscapeCsv(c.Category)},{c.ItemsSold},{c.Revenue},{c.Percentage}");
                        }
                    }

                    writer.WriteLine();
                    writer.WriteLine("Top Selling Items");
                    writer.WriteLine("Rank,Item Name,Quantity Sold,Revenue");
                    if (TopItemsGrid.ItemsSource is IEnumerable<TopSellingItem> topItems)
                    {
                        foreach (var item in topItems)
                        {
                            writer.WriteLine($"{item.Rank},{CsvExportHelper.EscapeCsv(item.ItemName)},{item.QuantitySold},{item.Revenue}");
                        }
                    }
                }

                MessageBox.Show(
                    $"Sales report exported to Excel (CSV) successfully!\n\nLocation: {filePath}",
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
    }

    public class CategorySalesData
    {
        public string Category { get; set; } = string.Empty;
        public int ItemsSold { get; set; }
        public decimal Revenue { get; set; }
        public decimal Percentage { get; set; }
    }

    public class TopSellingItem
    {
        public int Rank { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
    }

    internal static class CsvExportHelper
    {
        internal static string EscapeCsv(string value)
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
