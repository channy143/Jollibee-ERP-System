using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using JollibeeERP.Models;

namespace JollibeeERP.Views.Admin
{
    public partial class InventoryReportDialog : Window
    {
        private readonly List<Ingredient> _items;

        public InventoryReportDialog(List<Ingredient> items)
        {
            InitializeComponent();
            _items = items;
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
            try
            {
                var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                var reportsDir = Path.Combine(documentsPath, "Reports");
                Directory.CreateDirectory(reportsDir);

                var filePath = Path.Combine(reportsDir, $"InventoryReport_{DateTime.Now:yyyyMMdd}.txt");

                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    writer.WriteLine("Inventory Report");
                    writer.WriteLine($"Generated: {DateTime.Now:MMMM dd, yyyy HH:mm}");
                    writer.WriteLine();

                    writer.WriteLine($"Total Items: {TotalItemsText.Text}");
                    writer.WriteLine($"In Stock: {InStockText.Text}");
                    writer.WriteLine($"Low Stock: {LowStockText.Text}");
                    writer.WriteLine($"Out of Stock: {OutOfStockText.Text}");
                    writer.WriteLine();

                    writer.WriteLine("Inventory by Category:");
                    if (CategoryGrid.ItemsSource is IEnumerable<CategoryInventory> categories)
                    {
                        foreach (var c in categories)
                        {
                            writer.WriteLine($"- {c.Category}: {c.ItemCount} items, {c.TotalQuantity} total qty, {c.LowStockCount} low/out-of-stock");
                        }
                    }

                    writer.WriteLine();
                    writer.WriteLine("Items Requiring Reorder:");
                    if (LowStockGrid.ItemsSource is IEnumerable<Ingredient> lowStock)
                    {
                        foreach (var i in lowStock)
                        {
                            writer.WriteLine($"- {i.IngredientCode} - {i.Name}: {i.StockQuantity} {i.Unit} (reorder at {i.ReorderPoint})");
                        }
                    }
                }

                MessageBox.Show(
                    $"Inventory report exported to text (for PDF) successfully!\n\nLocation: {filePath}",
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

                var filePath = Path.Combine(reportsDir, $"InventoryReport_{DateTime.Now:yyyyMMdd}.csv");

                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    writer.WriteLine("Inventory Report");
                    writer.WriteLine($"Generated,{DateTime.Now:MMMM dd, yyyy HH:mm}");
                    writer.WriteLine();

                    writer.WriteLine("Summary");
                    writer.WriteLine($"Total Items,{TotalItemsText.Text}");
                    writer.WriteLine($"In Stock,{InStockText.Text}");
                    writer.WriteLine($"Low Stock,{LowStockText.Text}");
                    writer.WriteLine($"Out of Stock,{OutOfStockText.Text}");
                    writer.WriteLine();

                    writer.WriteLine("Category,Item Count,Total Quantity,Low Stock Items");
                    if (CategoryGrid.ItemsSource is IEnumerable<CategoryInventory> categories)
                    {
                        foreach (var c in categories)
                        {
                            writer.WriteLine($"{EscapeCsv(c.Category)},{c.ItemCount},{c.TotalQuantity},{c.LowStockCount}");
                        }
                    }

                    writer.WriteLine();
                    writer.WriteLine("Low Stock Items");
                    writer.WriteLine("Item Code,Item Name,Category,Current Qty,Reorder Level");
                    if (LowStockGrid.ItemsSource is IEnumerable<Ingredient> lowStock)
                    {
                        foreach (var i in lowStock)
                        {
                            writer.WriteLine($"{EscapeCsv(i.IngredientCode)},{EscapeCsv(i.Name)},{EscapeCsv(i.Category ?? "")},{i.StockQuantity},{i.ReorderPoint}");
                        }
                    }
                }

                MessageBox.Show(
                    $"Inventory report exported to Excel (CSV) successfully!\n\nLocation: {filePath}",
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

    public class CategoryInventory
    {
        public string Category { get; set; } = string.Empty;
        public int ItemCount { get; set; }
        public int TotalQuantity { get; set; }
        public int LowStockCount { get; set; }
    }
}
