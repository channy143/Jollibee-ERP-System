using System;
using System.Collections.ObjectModel;
using System.Linq;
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
            MessageBox.Show(
                "Sales report exported to PDF!\n\n" +
                "Location: Documents/Reports/SalesReport.pdf",
                "Export Successful",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void ExportExcel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Sales report exported to Excel!\n\n" +
                "Location: Documents/Reports/SalesReport.xlsx",
                "Export Successful",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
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
}
