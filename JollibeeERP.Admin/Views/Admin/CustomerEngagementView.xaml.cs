using System.Windows;
using System.Windows.Controls;

namespace JollibeeERP.Views.Admin
{
    public partial class CustomerEngagementView : Page
    {
        public CustomerEngagementView()
        {
            InitializeComponent();
        }

        private void ViewFeedback_Click(object sender, RoutedEventArgs e)
        {
            var feedbackWindow = new FeedbackViewerWindow();
            feedbackWindow.Show();
        }

        private void FeedbackAnalytics_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new FeedbackAnalyticsDialog();
            dialog.ShowDialog();
        }

        private void ManageLoyalty_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new LoyaltyProgramDialog();
            dialog.ShowDialog();
        }

        private void CreatePromotion_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CreatePromotionDialog();
            dialog.ShowDialog();
        }
    }
}
