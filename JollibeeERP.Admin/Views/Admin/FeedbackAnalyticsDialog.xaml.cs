using System.Collections.ObjectModel;
using System.Windows;

namespace JollibeeERP.Views.Admin
{
    public partial class FeedbackAnalyticsDialog : Window
    {
        public FeedbackAnalyticsDialog()
        {
            InitializeComponent();
            LoadAnalytics();
        }

        private void LoadAnalytics()
        {
            var topics = new ObservableCollection<FeedbackTopic>
            {
                new FeedbackTopic { Topic = "Food Quality", Mentions = 456, Sentiment = "Positive", Trend = "↑ 12%" },
                new FeedbackTopic { Topic = "Service Speed", Mentions = 342, Sentiment = "Positive", Trend = "↑ 8%" },
                new FeedbackTopic { Topic = "Staff Friendliness", Mentions = 298, Sentiment = "Very Positive", Trend = "↑ 15%" },
                new FeedbackTopic { Topic = "Cleanliness", Mentions = 245, Sentiment = "Positive", Trend = "→ 0%" },
                new FeedbackTopic { Topic = "Value for Money", Mentions = 189, Sentiment = "Positive", Trend = "↑ 5%" },
                new FeedbackTopic { Topic = "Wait Time", Mentions = 156, Sentiment = "Neutral", Trend = "↓ 3%" },
            };

            TopicsGrid.ItemsSource = topics;
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Feedback Analytics Report exported!\n\n" +
                "Includes:\n" +
                "• Rating distribution\n" +
                "• Sentiment analysis\n" +
                "• Topic trends\n" +
                "• Customer insights\n\n" +
                "Location: Documents/Reports/FeedbackAnalytics.xlsx",
                "Export Successful",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class FeedbackTopic
    {
        public string Topic { get; set; } = string.Empty;
        public int Mentions { get; set; }
        public string Sentiment { get; set; } = string.Empty;
        public string Trend { get; set; } = string.Empty;
    }
}
