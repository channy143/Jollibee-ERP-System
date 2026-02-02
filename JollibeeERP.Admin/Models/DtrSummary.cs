using System;

namespace JollibeeERP.Models
{
    public class DtrSummary
    {
        public DateTime Date { get; set; }
        public TimeSpan? ScheduledIn { get; set; }
        public TimeSpan? ScheduledOut { get; set; }
        public TimeSpan? TimeIn { get; set; }
        public TimeSpan? TimeOut { get; set; }
        public decimal HoursWorked { get; set; }
        public int LateMinutes { get; set; }
        public int UndertimeMinutes { get; set; }
        public decimal OvertimeHours { get; set; }
        public bool IsAbsent { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsRestDay { get; set; }
        public bool IsHoliday { get; set; }
        public decimal DailyTimeBasedDeduction { get; set; }
        public decimal DailyAbsenceDeduction { get; set; }
    }
}
