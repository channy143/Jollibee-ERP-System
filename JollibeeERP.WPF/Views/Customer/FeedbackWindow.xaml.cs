using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace JollibeeERP.Views.Customer
{
    public partial class FeedbackWindow : Window
    {
        private int selectedRating = 0;

        public FeedbackWindow()
        {
            InitializeComponent();
        }

        private void Star_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            selectedRating = int.Parse(button.Tag.ToString());

            // Reset all stars
            Star1.Foreground = Brushes.Gray;
            Star2.Foreground = Brushes.Gray;
            Star3.Foreground = Brushes.Gray;
            Star4.Foreground = Brushes.Gray;
            Star5.Foreground = Brushes.Gray;

            // Highlight selected stars
            if (selectedRating >= 1) Star1.Foreground = Brushes.Gold;
            if (selectedRating >= 2) Star2.Foreground = Brushes.Gold;
            if (selectedRating >= 3) Star3.Foreground = Brushes.Gold;
            if (selectedRating >= 4) Star4.Foreground = Brushes.Gold;
            if (selectedRating >= 5) Star5.Foreground = Brushes.Gold;

            // Update rating text
            string[] ratingTexts = { "", "Poor", "Fair", "Good", "Very Good", "Excellent" };
            RatingText.Text = $"{selectedRating} Star{(selectedRating > 1 ? "s" : "")} - {ratingTexts[selectedRating]}";
        }

        private void SubmitFeedback_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (selectedRating == 0)
            {
                MessageBox.Show("Please select a rating!", "Rating Required", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(CommentsTextBox.Text))
            {
                MessageBox.Show("Please enter your comments!", "Comments Required", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Get feedback type
            string feedbackType = ComplimentRadio.IsChecked == true ? "Compliment" :
                                 SuggestionRadio.IsChecked == true ? "Suggestion" : "Complaint";

            // Get category
            var category = (CategoryComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            // Create feedback summary
            var feedbackId = $"FB{DateTime.Now:yyyyMMddHHmmss}";
            var summary = $"Feedback ID: {feedbackId}\n\n" +
                         $"Rating: {selectedRating} Stars\n" +
                         $"Category: {category}\n" +
                         $"Type: {feedbackType}\n\n" +
                         $"Comments:\n{CommentsTextBox.Text}\n\n";

            if (!string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                summary += $"Name: {NameTextBox.Text}\n";
            }
            if (!string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                summary += $"Email: {EmailTextBox.Text}\n";
            }
            if (!string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                summary += $"Phone: {PhoneTextBox.Text}\n";
            }

            // Show confirmation
            MessageBox.Show(
                $"✅ Thank you for your feedback!\n\n{summary}\n" +
                $"Your feedback has been recorded and will be reviewed by our team.\n\n" +
                $"We appreciate your time and input!",
                "Feedback Submitted",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            // Return to user portal
            var userPortal = new UserPortalWindow();
            userPortal.Show();
            this.Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var userPortal = new UserPortalWindow();
            userPortal.Show();
            this.Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
