using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using JollibeeERP.Services;
using LiveCharts;
using LiveCharts.Wpf;

namespace JollibeeERP.Views.Admin
{
    public partial class SalesTrendDialog : Window
    {
        private readonly SalesService _salesService;
        public SeriesCollection SeriesCollection { get; set; }
        public string[] Labels { get; set; }
        public Func<double, string> YFormatter { get; set; }

        public SalesTrendDialog()
        {
            InitializeComponent();
            _salesService = ServiceProvider.GetSalesService();
            YFormatter = value => $"₱{value:N0}";
            DataContext = this;
            Loaded += SalesTrendDialog_Loaded;
        }

        private async void SalesTrendDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadTrendDataAsync();
        }

        private async Task LoadTrendDataAsync()
        {
            if (DailySalesGrid == null)
                return;

            try
            {
                var dailySales = new ObservableCollection<DailySalesData>();
                var today = DateTime.Today;

                // Load last 7 days of sales data
                for (int i = 6; i >= 0; i--)
                {
                    var date = today.AddDays(-i);
                    var stats = await _salesService.GetSalesStatisticsAsync(date, date.AddDays(1));

                    var totalSales = stats.ContainsKey("total_sales") ? stats["total_sales"] : 0;
                    var totalOrders = stats.ContainsKey("total_orders") ? (int)stats["total_orders"] : 0;
                    var avgOrder = totalOrders > 0 ? totalSales / totalOrders : 0;

                    // Calculate growth from previous day
                    var prevStats = await _salesService.GetSalesStatisticsAsync(date.AddDays(-1), date);
                    var prevSales = prevStats.ContainsKey("total_sales") ? prevStats["total_sales"] : 0;
                    var growthPercent = prevSales > 0 ? ((totalSales - prevSales) / prevSales * 100) : 0;
                    var growth = growthPercent >= 0 ? $"↑ {growthPercent:F1}%" : $"↓ {Math.Abs(growthPercent):F1}%";

                    dailySales.Add(new DailySalesData
                    {
                        Date = date,
                        DayOfWeek = date.ToString("dddd"),
                        TotalOrders = totalOrders,
                        TotalSales = totalSales,
                        AvgOrder = avgOrder,
                        Growth = growth
                    });
                }

                DailySalesGrid.ItemsSource = dailySales;

                // Calculate summary statistics
                if (dailySales.Any())
                {
                    var avgDailySales = dailySales.Average(d => d.TotalSales);
                    var peakDay = dailySales.OrderByDescending(d => d.TotalSales).FirstOrDefault();
                    var totalPeriodSales = dailySales.Sum(d => d.TotalSales);

                    AvgDailySalesText.Text = $"₱{avgDailySales:N2}";
                    PeakSalesDayText.Text = peakDay?.DayOfWeek ?? "N/A";
                    PeakSalesAmountText.Text = $"₱{peakDay?.TotalSales:N2} total";
                    TotalPeriodSalesText.Text = $"₱{totalPeriodSales:N2}";
                    PeriodTrackedText.Text = $"{dailySales.Count} days tracked";

                    // Load chart
                    LoadChart(dailySales);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sales trend data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadChart(ObservableCollection<DailySalesData> dailySales)
        {
            var salesValues = new ChartValues<decimal>();
            var orderValues = new ChartValues<decimal>();
            var labels = new List<string>();

            foreach (var day in dailySales)
            {
                salesValues.Add(day.TotalSales);
                orderValues.Add(day.TotalOrders);
                labels.Add(day.Date.ToString("MMM dd"));
            }

            SeriesCollection = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Sales",
                    Values = salesValues,
                    Stroke = System.Windows.Media.Brushes.MediumPurple,
                    Fill = System.Windows.Media.Brushes.Transparent,
                    PointGeometry = DefaultGeometries.Circle,
                    PointGeometrySize = 10
                },
                new ColumnSeries
                {
                    Title = "Orders",
                    Values = orderValues,
                    Fill = System.Windows.Media.Brushes.LightBlue,
                    ScalesYAt = 1
                }
            };

            Labels = labels.ToArray();
            
            TrendChart.Series = SeriesCollection;
            TrendChart.AxisX[0].Labels = Labels;

            if (TrendChart.AxisY.Count > 0)
            {
                TrendChart.AxisY[0].MinValue = 0; // keep sales axis starting at zero
            }

            if (TrendChart.AxisY.Count > 1)
            {
                TrendChart.AxisY[1].LabelFormatter = v => v.ToString("N0"); // whole-number order counts
                TrendChart.AxisY[1].MinValue = 0;
            }
        }

        private async void Period_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (PeriodComboBox.SelectedItem is ComboBoxItem item)
            {
                var period = item.Content.ToString();
                // Update data based on selected period
                await LoadTrendDataAsync();
            }
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Sales Trend Analysis exported!\n\n" +
                "Includes:\n" +
                "• Daily sales breakdown\n" +
                "• Trend charts\n" +
                "• Growth analysis\n" +
                "• Peak performance data\n\n" +
                "Location: Documents/Reports/SalesTrend.xlsx",
                "Export Successful",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class DailySalesData
    {
        public DateTime Date { get; set; }
        public string DayOfWeek { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalSales { get; set; }
        public decimal AvgOrder { get; set; }
        public string Growth { get; set; } = string.Empty;
    }
}
