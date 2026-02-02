using System.Windows;
using JollibeeERP.Services;

namespace JollibeeERP.Views.Admin
{
    public partial class PayrollSettingsDialog : Window
    {
        private readonly PayrollSettingsService _settingsService;

        public PayrollSettingsDialog()
        {
            InitializeComponent();
            _settingsService = new PayrollSettingsService();
            Loaded += PayrollSettingsDialog_Loaded;
        }

        private void PayrollSettingsDialog_Loaded(object sender, RoutedEventArgs e)
        {
            var settings = _settingsService.GetSettings();
            TaxRateTextBox.Text = settings.TaxRate.ToString();
            SSSRateTextBox.Text = settings.SSSRate.ToString();
            PhilHealthRateTextBox.Text = settings.PhilHealthRate.ToString();
            PagIbigRateTextBox.Text = settings.PagIbigRate.ToString();
            OTRateTextBox.Text = settings.OTRate.ToString();
            HolidayOTRateTextBox.Text = settings.HolidayOTRate.ToString();
            NightDiffTextBox.Text = settings.NightDiffPercent.ToString();
            WorkingDaysTextBox.Text = settings.WorkingDaysPerMonth.ToString();
            WorkingHoursTextBox.Text = settings.WorkingHoursPerDay.ToString();
            LateGraceMinutesTextBox.Text = settings.LateGraceMinutes.ToString();
            MorningStartTextBox.Text = settings.MorningShiftStart.ToString(@"hh\:mm");
            MorningEndTextBox.Text = settings.MorningShiftEnd.ToString(@"hh\:mm");
            AfternoonStartTextBox.Text = settings.AfternoonShiftStart.ToString(@"hh\:mm");
            AfternoonEndTextBox.Text = settings.AfternoonShiftEnd.ToString(@"hh\:mm");
            EveningStartTextBox.Text = settings.EveningShiftStart.ToString(@"hh\:mm");
            EveningEndTextBox.Text = settings.EveningShiftEnd.ToString(@"hh\:mm");
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Validate inputs
            if (!ValidateSettings())
                return;

            var settings = new PayrollSettings
            {
                TaxRate = decimal.Parse(TaxRateTextBox.Text),
                SSSRate = decimal.Parse(SSSRateTextBox.Text),
                PhilHealthRate = decimal.Parse(PhilHealthRateTextBox.Text),
                PagIbigRate = decimal.Parse(PagIbigRateTextBox.Text),
                OTRate = decimal.Parse(OTRateTextBox.Text),
                HolidayOTRate = decimal.Parse(HolidayOTRateTextBox.Text),
                NightDiffPercent = decimal.Parse(NightDiffTextBox.Text),
                WorkingDaysPerMonth = int.Parse(WorkingDaysTextBox.Text),
                WorkingHoursPerDay = int.Parse(WorkingHoursTextBox.Text),
                LateGraceMinutes = int.Parse(LateGraceMinutesTextBox.Text),
                MorningShiftStart = System.TimeSpan.Parse(MorningStartTextBox.Text),
                MorningShiftEnd = System.TimeSpan.Parse(MorningEndTextBox.Text),
                AfternoonShiftStart = System.TimeSpan.Parse(AfternoonStartTextBox.Text),
                AfternoonShiftEnd = System.TimeSpan.Parse(AfternoonEndTextBox.Text),
                EveningShiftStart = System.TimeSpan.Parse(EveningStartTextBox.Text),
                EveningShiftEnd = System.TimeSpan.Parse(EveningEndTextBox.Text)
            };

            _settingsService.UpdateSettings(settings);

            MessageBox.Show(
                "Payroll settings saved successfully!\n\n" +
                "New settings will be applied to future payroll processing.",
                "Settings Saved",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Reset all settings to default values?",
                "Reset Settings",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                TaxRateTextBox.Text = "15";
                SSSRateTextBox.Text = "4.5";
                PhilHealthRateTextBox.Text = "2.5";
                PagIbigRateTextBox.Text = "2";
                OTRateTextBox.Text = "1.25";
                HolidayOTRateTextBox.Text = "2.0";
                NightDiffTextBox.Text = "10";
                WorkingDaysTextBox.Text = "22";
                WorkingHoursTextBox.Text = "8";
                LateGraceMinutesTextBox.Text = "5";
                MorningStartTextBox.Text = "07:00";
                MorningEndTextBox.Text = "15:00";
                AfternoonStartTextBox.Text = "15:00";
                AfternoonEndTextBox.Text = "23:00";
                EveningStartTextBox.Text = "23:00";
                EveningEndTextBox.Text = "07:00";
                PayFrequencyComboBox.SelectedIndex = 0;

                _settingsService.UpdateSettings(new PayrollSettings());

                MessageBox.Show("Settings reset to default values.", "Reset Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateSettings()
        {
            if (!decimal.TryParse(TaxRateTextBox.Text, out decimal taxRate) || taxRate < 0 || taxRate > 100)
            {
                MessageBox.Show("Please enter a valid tax rate (0-100).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(OTRateTextBox.Text, out decimal otRate) || otRate < 1)
            {
                MessageBox.Show("Please enter a valid overtime rate (minimum 1.0).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(WorkingDaysTextBox.Text, out int workingDays) || workingDays < 1 || workingDays > 31)
            {
                MessageBox.Show("Please enter valid working days (1-31).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(LateGraceMinutesTextBox.Text, out int graceMinutes) || graceMinutes < 0 || graceMinutes > 120)
            {
                MessageBox.Show("Please enter a valid late grace period in minutes (0-120).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!System.TimeSpan.TryParse(MorningStartTextBox.Text, out _) || !System.TimeSpan.TryParse(MorningEndTextBox.Text, out _))
            {
                MessageBox.Show("Please enter valid morning shift times in HH:MM format.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!System.TimeSpan.TryParse(AfternoonStartTextBox.Text, out _) || !System.TimeSpan.TryParse(AfternoonEndTextBox.Text, out _))
            {
                MessageBox.Show("Please enter valid afternoon shift times in HH:MM format.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!System.TimeSpan.TryParse(EveningStartTextBox.Text, out _) || !System.TimeSpan.TryParse(EveningEndTextBox.Text, out _))
            {
                MessageBox.Show("Please enter valid evening shift times in HH:MM format.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }
    }
}
