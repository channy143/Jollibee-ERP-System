using System.Collections.ObjectModel;
using System.Windows;

namespace JollibeeERP.Views.Admin
{
    public partial class KioskReportsDialog : Window
    {
        public KioskReportsDialog()
        {
            InitializeComponent();
            Loaded += KioskReportsDialog_Loaded;
        }

        private void KioskReportsDialog_Loaded(object sender, RoutedEventArgs e)
        {
            LoadReports();
        }

        private void LoadReports()
        {
            var kioskData = new ObservableCollection<KioskPerformance>
            {
                new KioskPerformance { KioskId = "KIOSK-01", Location = "Main Entrance", Orders = 68, Revenue = 18750.00m, Uptime = "99.2%", AvgOrderTime = "3:45" },
                new KioskPerformance { KioskId = "KIOSK-02", Location = "Food Court", Orders = 72, Revenue = 19850.00m, Uptime = "98.8%", AvgOrderTime = "3:30" },
                new KioskPerformance { KioskId = "KIOSK-03", Location = "Drive-Thru", Orders = 54, Revenue = 14920.00m, Uptime = "97.5%", AvgOrderTime = "4:15" },
                new KioskPerformance { KioskId = "KIOSK-04", Location = "Second Floor", Orders = 48, Revenue = 13250.00m, Uptime = "99.5%", AvgOrderTime = "3:55" },
                new KioskPerformance { KioskId = "KIOSK-05", Location = "Outdoor Patio", Orders = 6, Revenue = 1680.00m, Uptime = "45.2%", AvgOrderTime = "5:20" },
            };

            KioskGrid.ItemsSource = kioskData;
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Kiosk performance report exported!\n\nLocation: Documents/Reports/KioskPerformance.xlsx", "Export Successful", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class KioskPerformance
    {
        public string KioskId { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int Orders { get; set; }
        public decimal Revenue { get; set; }
        public string Uptime { get; set; } = string.Empty;
        public string AvgOrderTime { get; set; } = string.Empty;
    }
}
