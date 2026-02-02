using System;

namespace JollibeeERP.Services
{
    public class PayrollSettings
    {
        public decimal TaxRate { get; set; } = 15m;
        public decimal SSSRate { get; set; } = 4.5m;
        public decimal PhilHealthRate { get; set; } = 2.5m;
        public decimal PagIbigRate { get; set; } = 2m;
        public decimal OTRate { get; set; } = 1.25m;
        public decimal HolidayOTRate { get; set; } = 2.0m;
        public decimal NightDiffPercent { get; set; } = 10m;
        public int WorkingDaysPerMonth { get; set; } = 22;
        public int WorkingHoursPerDay { get; set; } = 8;
        public int LateGraceMinutes { get; set; } = 5;

        // Standard shift templates (used by schedule calendar)
        public TimeSpan MorningShiftStart { get; set; } = new TimeSpan(7, 0, 0);
        public TimeSpan MorningShiftEnd { get; set; } = new TimeSpan(15, 0, 0);
        public TimeSpan AfternoonShiftStart { get; set; } = new TimeSpan(15, 0, 0);
        public TimeSpan AfternoonShiftEnd { get; set; } = new TimeSpan(23, 0, 0);
        public TimeSpan EveningShiftStart { get; set; } = new TimeSpan(23, 0, 0);
        public TimeSpan EveningShiftEnd { get; set; } = new TimeSpan(7, 0, 0); // next day

        public decimal TotalDeductionRate
        {
            get { return TaxRate + SSSRate + PhilHealthRate + PagIbigRate; }
        }
    }

    public class PayrollSettingsService
    {
        private static PayrollSettings _currentSettings = new PayrollSettings();

        public PayrollSettings GetSettings()
        {
            return _currentSettings;
        }

        public void UpdateSettings(PayrollSettings settings)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            _currentSettings = settings;
        }
    }
}
