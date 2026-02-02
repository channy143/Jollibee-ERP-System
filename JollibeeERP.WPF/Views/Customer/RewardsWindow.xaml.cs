using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace JollibeeERP.Views.Customer
{
    public partial class RewardsWindow : Window
    {
        private int currentPoints = 1250;

        public RewardsWindow()
        {
            InitializeComponent();
            LoadRewards();
            LoadTransactions();
        }

        private void LoadRewards()
        {
            var rewards = new List<Reward>
            {
                new Reward { Name = "Free Yumburger", Description = "Classic beef burger", Points = 200, Icon = "🍔" },
                new Reward { Name = "Free Chickenjoy", Description = "1pc fried chicken", Points = 300, Icon = "🍗" },
                new Reward { Name = "Free Fries", Description = "Regular french fries", Points = 150, Icon = "🍟" },
                new Reward { Name = "Free Sundae", Description = "Chocolate ice cream", Points = 100, Icon = "🍦" },
                new Reward { Name = "Free Drink", Description = "Any regular drink", Points = 120, Icon = "🥤" },
                new Reward { Name = "20% Off Voucher", Description = "Valid for any order", Points = 500, Icon = "🎟️" },
                new Reward { Name = "Free Peach Mango Pie", Description = "Dessert pie", Points = 150, Icon = "🥧" },
                new Reward { Name = "Family Meal Discount", Description = "₱100 off family meals", Points = 800, Icon = "🍽️" }
            };

            RewardsControl.ItemsSource = rewards;
        }

        private void LoadTransactions()
        {
            var transactions = new List<Transaction>
            {
                new Transaction { Description = "Purchase at Jollibee SM Mall", Date = "Nov 8, 2025", Points = "+125 pts", IsPositive = true },
                new Transaction { Description = "Redeemed Free Sundae", Date = "Nov 5, 2025", Points = "-100 pts", IsPositive = false },
                new Transaction { Description = "Purchase at Jollibee Ayala", Date = "Nov 3, 2025", Points = "+85 pts", IsPositive = true },
                new Transaction { Description = "Birthday Bonus", Date = "Nov 1, 2025", Points = "+500 pts", IsPositive = true },
                new Transaction { Description = "Purchase at Jollibee Robinsons", Date = "Oct 28, 2025", Points = "+95 pts", IsPositive = true },
                new Transaction { Description = "Redeemed Free Yumburger", Date = "Oct 25, 2025", Points = "-200 pts", IsPositive = false }
            };

            TransactionsControl.ItemsSource = transactions;
        }

        private void RedeemReward_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var reward = button.Tag as Reward;

            if (currentPoints < reward.Points)
            {
                MessageBox.Show(
                    $"Insufficient points!\n\nYou need {reward.Points} points but only have {currentPoints} points.\n\nEarn {reward.Points - currentPoints} more points to redeem this reward.",
                    "Insufficient Points",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Redeem Reward?\n\n{reward.Icon} {reward.Name}\n{reward.Description}\n\nCost: {reward.Points} points\nYour Balance: {currentPoints} points\nNew Balance: {currentPoints - reward.Points} points",
                "Confirm Redemption",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                currentPoints -= reward.Points;
                PointsBalanceText.Text = currentPoints.ToString("N0");

                var voucherCode = $"JB{DateTime.Now:yyyyMMddHHmmss}";
                MessageBox.Show(
                    $"🎉 Reward Redeemed!\n\n{reward.Icon} {reward.Name}\n\nVoucher Code: {voucherCode}\n\nShow this code at the counter to claim your reward.\n\nNew Points Balance: {currentPoints} pts",
                    "Redemption Successful",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Reload transactions to show the redemption
                LoadTransactions();
            }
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

    public class Reward
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Points { get; set; }
        public string Icon { get; set; }
    }

    public class Transaction
    {
        public string Description { get; set; }
        public string Date { get; set; }
        public string Points { get; set; }
        public bool IsPositive { get; set; }
    }
}
