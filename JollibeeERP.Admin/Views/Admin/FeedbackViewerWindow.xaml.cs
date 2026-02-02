using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace JollibeeERP.Views.Admin
{
    public partial class FeedbackViewerWindow : Window
    {
        private ObservableCollection<FeedbackItem> allFeedback;
        private ObservableCollection<FeedbackItem> filteredFeedback;

        public FeedbackViewerWindow()
        {
            InitializeComponent();
            LoadFeedback();
        }

        private void LoadFeedback()
        {
            allFeedback = new ObservableCollection<FeedbackItem>
            {
                new FeedbackItem
                {
                    CustomerName = "Maria Santos",
                    Rating = "⭐⭐⭐⭐⭐",
                    RatingValue = 5,
                    Comment = "Excellent service! The Chickenjoy was crispy and delicious. Staff were very friendly and accommodating.",
                    Date = DateTime.Now.AddDays(-1),
                    Category = "Food Quality",
                    CategoryColor = new SolidColorBrush(Color.FromRgb(34, 197, 94))
                },
                new FeedbackItem
                {
                    CustomerName = "Juan Dela Cruz",
                    Rating = "⭐⭐⭐⭐",
                    RatingValue = 4,
                    Comment = "Good food and fast service. The only issue was the waiting time during peak hours.",
                    Date = DateTime.Now.AddDays(-2),
                    Category = "Service",
                    CategoryColor = new SolidColorBrush(Color.FromRgb(59, 130, 246))
                },
                new FeedbackItem
                {
                    CustomerName = "Ana Reyes",
                    Rating = "⭐⭐⭐⭐⭐",
                    RatingValue = 5,
                    Comment = "Love the new menu items! The Amazing Aloha burger is fantastic. Clean restaurant and great ambiance.",
                    Date = DateTime.Now.AddDays(-3),
                    Category = "Food Quality",
                    CategoryColor = new SolidColorBrush(Color.FromRgb(34, 197, 94))
                },
                new FeedbackItem
                {
                    CustomerName = "Pedro Garcia",
                    Rating = "⭐⭐⭐",
                    RatingValue = 3,
                    Comment = "Food was okay but the order took longer than expected. Staff could be more attentive.",
                    Date = DateTime.Now.AddDays(-4),
                    Category = "Service",
                    CategoryColor = new SolidColorBrush(Color.FromRgb(59, 130, 246))
                },
                new FeedbackItem
                {
                    CustomerName = "Lisa Tan",
                    Rating = "⭐⭐⭐⭐⭐",
                    RatingValue = 5,
                    Comment = "Best Jollibee branch! Always clean, staff are polite, and food is consistently good.",
                    Date = DateTime.Now.AddDays(-5),
                    Category = "Overall Experience",
                    CategoryColor = new SolidColorBrush(Color.FromRgb(139, 92, 246))
                },
                new FeedbackItem
                {
                    CustomerName = "Carlos Mendoza",
                    Rating = "⭐⭐⭐⭐",
                    RatingValue = 4,
                    Comment = "Great value for money. The family meals are perfect for gatherings.",
                    Date = DateTime.Now.AddDays(-6),
                    Category = "Value",
                    CategoryColor = new SolidColorBrush(Color.FromRgb(245, 158, 11))
                },
            };

            filteredFeedback = new ObservableCollection<FeedbackItem>(allFeedback);
            FeedbackItemsControl.ItemsSource = filteredFeedback;
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (allFeedback == null || FilterComboBox?.SelectedItem == null)
                return;

            if (FilterComboBox.SelectedItem is ComboBoxItem item && item.Content != null)
            {
                var filter = item.Content.ToString();
                
                if (string.IsNullOrEmpty(filter))
                    return;

                if (filter == "All Ratings")
                {
                    filteredFeedback = new ObservableCollection<FeedbackItem>(allFeedback);
                }
                else
                {
                    var parts = filter.Split(' ');
                    if (parts.Length > 0 && int.TryParse(parts[0], out int stars))
                    {
                        filteredFeedback = new ObservableCollection<FeedbackItem>(
                            allFeedback.Where(f => f.RatingValue == stars));
                    }
                    else
                    {
                        filteredFeedback = new ObservableCollection<FeedbackItem>(allFeedback);
                    }
                }

                FeedbackItemsControl.ItemsSource = filteredFeedback;
            }
        }

        private void Reply_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is FeedbackItem feedback)
            {
                MessageBox.Show(
                    $"Reply to {feedback.CustomerName}\n\n" +
                    $"This would open a dialog to compose a response to the customer's feedback.",
                    "Reply to Feedback",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void ExportReport_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Feedback report would be exported to Excel format with:\n\n" +
                "• Customer ratings summary\n" +
                "• Feedback by category\n" +
                "• Trend analysis\n" +
                "• Response rate statistics",
                "Export Report",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    public class FeedbackItem
    {
        public string CustomerName { get; set; } = string.Empty;
        public string Rating { get; set; } = string.Empty;
        public int RatingValue { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Category { get; set; } = string.Empty;
        public SolidColorBrush CategoryColor { get; set; } = new SolidColorBrush(Colors.Gray);
    }
}
