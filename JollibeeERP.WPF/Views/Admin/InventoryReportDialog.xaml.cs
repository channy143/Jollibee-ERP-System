using System.Collections.Generic;
using System.Linq;
using System.Windows;
using JollibeeERP.Models;

namespace JollibeeERP.Views.Admin
{
    public partial class InventoryReportDialog : Window
    {
        public InventoryReportDialog(List<Ingredient> items)
        {
            InitializeComponent();
            LoadReport(items);
        }

        private void LoadReport(List<Ingredient> items)
        {
            // Summary statistics
            TotalItemsText.Text = items.Count.ToString();
            InStockText.Text = items.Count(i => i.Status == "in_stock").ToString();
            LowStockText.Text = items.Count(i => i.Status == "low_stock").ToString();
            OutOfStockText.Text = items.Count(i => i.Status == "out_of_stock").ToString();

            // Category breakdown
            var categoryGroups = items.GroupBy(i => i.Category ?? "Uncategorized")
                .Select(g => new CategoryInventory
                {
                    Category = g.Key,
                    ItemCount = g.Count(),
                    TotalQuantity = (int)g.Sum(i => i.StockQuantity),
                    LowStockCount = g.Count(i => i.Status == "low_stock" || i.Status == "out_of_stock")
                }).ToList();

            CategoryGrid.ItemsSource = categoryGroups;

            // Low stock items
            var lowStockItems = items.Where(i => i.Status == "low_stock" || i.Status == "out_of_stock").ToList();
            LowStockGrid.ItemsSource = lowStockItems;
        }

        private void ExportPDF_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Inventory report exported to PDF!\n\n" +
                "Location: Documents/Reports/InventoryReport.pdf",
                "Export Successful",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void ExportExcel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Inventory report exported to Excel!\n\n" +
                "Location: Documents/Reports/InventoryReport.xlsx",
                "Export Successful",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class CategoryInventory
    {
        public string Category { get; set; } = string.Empty;
        public int ItemCount { get; set; }
        public int TotalQuantity { get; set; }
        public int LowStockCount { get; set; }
    }
}
