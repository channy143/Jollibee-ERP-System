using System;
using System.Linq;
using System.Windows;

namespace JollibeeERP.Views.Admin
{
    public partial class TimePickerDialog : Window
    {
        public TimeSpan SelectedTime { get; private set; }

        public TimePickerDialog(TimeSpan? initialTime = null)
        {
            InitializeComponent();

            HourComboBox.ItemsSource = Enumerable.Range(1, 12)
                .Select(h => h.ToString("D2"))
                .ToList();

            MinuteComboBox.ItemsSource = Enumerable.Range(0, 60)
                .Select(m => m.ToString("D2"))
                .ToList();

            var time = initialTime ?? TimeSpan.Zero;
            int hour24 = time.Hours;
            string ampm = hour24 >= 12 ? "PM" : "AM";
            int hour12 = hour24 % 12;
            if (hour12 == 0) hour12 = 12;

            HourComboBox.SelectedItem = hour12.ToString("D2");
            MinuteComboBox.SelectedItem = time.Minutes.ToString("D2");
            AmPmComboBox.ItemsSource = new[] { "AM", "PM" };
            AmPmComboBox.SelectedItem = ampm;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (HourComboBox.SelectedItem is string hour &&
                MinuteComboBox.SelectedItem is string minute &&
                AmPmComboBox.SelectedItem is string ampm &&
                int.TryParse(hour, out var h12) &&
                int.TryParse(minute, out var m))
            {
                int h24 = h12 % 12;
                if (string.Equals(ampm, "PM", StringComparison.OrdinalIgnoreCase))
                {
                    h24 += 12;
                }

                SelectedTime = new TimeSpan(h24, m, 0);
                DialogResult = true;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
