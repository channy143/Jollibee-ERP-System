using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using JollibeeERP.Services;
using LiveCharts;
using LiveCharts.Wpf;

namespace JollibeeERP.Views.Admin
{
    public partial class SalesReportsView : Page
    {
        private readonly SalesService _salesService;
        public SeriesCollection SeriesCollection { get; set; }
        public string[] Labels { get; set; }
        public Func<double, string> YFormatter { get; set; }

        public SalesReportsView()
        {
            InitializeComponent();
            _salesService = ServiceProvider.GetSalesService();
            ReportDatePicker.SelectedDate = DateTime.Now;
            
            YFormatter = value => $"₱{value:N0}";
            DataContext = this;
            Loaded += SalesReportsView_Loaded;
        }

        private async void SalesReportsView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadSalesStatisticsAsync();
        }

        private async Task LoadSalesStatisticsAsync()
        {
            try
            {
                var today = DateTime.Today;
                var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
                var startOfMonth = new DateTime(today.Year, today.Month, 1);

                // Get today's sales
                var todayStats = await _salesService.GetSalesStatisticsAsync(today, today.AddDays(1));
                var todaySales = todayStats.ContainsKey("total_sales") ? todayStats["total_sales"] : 0;

                // Get this week's sales
                var weekStats = await _salesService.GetSalesStatisticsAsync(startOfWeek, today.AddDays(1));
                var weekSales = weekStats.ContainsKey("total_sales") ? weekStats["total_sales"] : 0;
                var weekOrders = weekStats.ContainsKey("total_orders") ? (int)weekStats["total_orders"] : 0;

                // Get this month's sales
                var monthStats = await _salesService.GetSalesStatisticsAsync(startOfMonth, today.AddDays(1));
                var monthSales = monthStats.ContainsKey("total_sales") ? monthStats["total_sales"] : 0;
                var monthOrders = monthStats.ContainsKey("total_orders") ? (int)monthStats["total_orders"] : 0;

                // Get yesterday's sales for comparison
                var yesterdayStats = await _salesService.GetSalesStatisticsAsync(today.AddDays(-1), today);
                var yesterdaySales = yesterdayStats.ContainsKey("total_sales") ? yesterdayStats["total_sales"] : 0;

                // Calculate growth percentage
                var growthPercent = yesterdaySales > 0 ? ((todaySales - yesterdaySales) / yesterdaySales * 100) : 0;
                var growthText = growthPercent >= 0 ? $"↑ {growthPercent:F1}% from yesterday" : $"↓ {Math.Abs(growthPercent):F1}% from yesterday";

                // Update UI
                TodaySalesText.Text = $"₱{todaySales:N2}";
                TodayGrowthText.Text = growthText;
                WeekSalesText.Text = $"₱{weekSales:N2}";
                WeekOrdersText.Text = $"{weekOrders} orders";
                MonthSalesText.Text = $"₱{monthSales:N2}";
                MonthOrdersText.Text = $"{monthOrders} orders";

                // Load chart data
                await LoadSalesChartAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sales statistics: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadSalesChartAsync()
        {
            try
            {
                var salesData = new ChartValues<decimal>();
                var labels = new List<string>();
                var today = DateTime.Today;

                // Load last 7 days
                for (int i = 6; i >= 0; i--)
                {
                    var date = today.AddDays(-i);
                    var stats = await _salesService.GetSalesStatisticsAsync(date, date.AddDays(1));
                    var sales = stats.ContainsKey("total_sales") ? stats["total_sales"] : 0;
                    
                    salesData.Add(sales);
                    labels.Add(date.ToString("ddd"));
                }

                SeriesCollection = new SeriesCollection
                {
                    new ColumnSeries
                    {
                        Title = "Daily Sales",
                        Values = salesData,
                        Fill = System.Windows.Media.Brushes.MediumPurple
                    }
                };

                Labels = labels.ToArray();
                
                SalesChart.Series = SeriesCollection;
                SalesChart.AxisX[0].Labels = Labels;

                if (SalesChart.AxisY.Count > 0)
                {
                    SalesChart.AxisY[0].MinValue = 0; // keep chart from spanning negative values when sales are zero
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading chart: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            var reportType = (ReportTypeComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            var selectedDate = ReportDatePicker.SelectedDate ?? DateTime.Now;

            var dialog = new SalesReportDialog(reportType ?? "Daily Sales", selectedDate);
            dialog.ShowDialog();
        }

        private void ViewSalesTrend_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SalesTrendDialog();
            dialog.ShowDialog();
        }

        private void ExportReport_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Export Sales Report\n\n" +
                "Report would be exported to:\n" +
                "• Excel (.xlsx)\n" +
                "• PDF Document\n" +
                "• CSV File\n\n" +
                "Location: Documents/Reports/",
                "Export Report",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
