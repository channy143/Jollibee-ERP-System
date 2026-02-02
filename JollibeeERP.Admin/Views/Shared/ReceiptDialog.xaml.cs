using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace JollibeeERP.Views.Shared
{
    public partial class ReceiptDialog : Window
    {
        public ReceiptDialog(ReceiptData receiptData)
        {
            InitializeComponent();
            LoadReceiptData(receiptData);
        }

        private void LoadReceiptData(ReceiptData data)
        {
            // Receipt details
            ReceiptNumberText.Text = data.ReceiptNumber;
            DateText.Text = data.Date.ToString("MMM dd, yyyy hh:mm tt");
            CashierText.Text = data.Cashier ?? "System";
            OrderTypeText.Text = data.OrderType;

            // Items
            ItemsList.ItemsSource = data.Items;

            // Totals
            SubtotalText.Text = $"₱{data.Subtotal:F2}";
            TaxText.Text = $"₱{data.Tax:F2}";
            TotalText.Text = $"₱{data.Total:F2}";

            // Payment
            PaymentMethodText.Text = data.PaymentMethod;
            AmountPaidText.Text = $"₱{data.AmountPaid:F2}";
            ChangeText.Text = $"₱{data.Change:F2}";
        }

        private void Print_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    // Get the receipt content
                    var visual = ReceiptContent;

                    // Print
                    printDialog.PrintVisual(visual, "Jollibee Receipt");

                    MessageBox.Show("Receipt sent to printer!", "Print", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing receipt:\n{ex.Message}", "Print Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "PNG Image|*.png|JPEG Image|*.jpg|PDF Document|*.pdf",
                    FileName = $"Receipt_{ReceiptNumberText.Text}_{DateTime.Now:yyyyMMdd_HHmmss}"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    var visual = ReceiptContent;
                    var bounds = VisualTreeHelper.GetDescendantBounds(visual);

                    // Create render target
                    RenderTargetBitmap renderTarget = new RenderTargetBitmap(
                        (int)bounds.Width, (int)bounds.Height, 96, 96, PixelFormats.Pbgra32);

                    // Render the visual
                    DrawingVisual drawingVisual = new DrawingVisual();
                    using (DrawingContext context = drawingVisual.RenderOpen())
                    {
                        VisualBrush visualBrush = new VisualBrush(visual);
                        context.DrawRectangle(visualBrush, null, new Rect(new Point(), bounds.Size));
                    }

                    renderTarget.Render(drawingVisual);

                    // Save to file
                    BitmapEncoder encoder;
                    if (saveDialog.FileName.EndsWith(".jpg"))
                        encoder = new JpegBitmapEncoder();
                    else
                        encoder = new PngBitmapEncoder();

                    encoder.Frames.Add(BitmapFrame.Create(renderTarget));

                    using (FileStream stream = new FileStream(saveDialog.FileName, FileMode.Create))
                    {
                        encoder.Save(stream);
                    }

                    MessageBox.Show($"Receipt saved to:\n{saveDialog.FileName}", "Save Successful", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving receipt:\n{ex.Message}", "Save Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    public class ReceiptData
    {
        public string ReceiptNumber { get; set; }
        public DateTime Date { get; set; }
        public string Cashier { get; set; }
        public string OrderType { get; set; }
        public string? CustomerName { get; set; }
        public List<ReceiptItem> Items { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }
        public string PaymentMethod { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal Change { get; set; }
    }

    public class ReceiptItem
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total => Price * Quantity;
    }
}
