using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JollibeeERP.Models;
using JollibeeERP.Helpers;

namespace JollibeeERP.Services
{
    public class EmployeeService
    {
        private readonly DatabaseContext _context;

        public EmployeeService(DatabaseContext context)
        {
            _context = context;
        }

        // EMPLOYEES
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees
                .Include(e => e.User)
                .OrderBy(e => e.LastName)
                .ToListAsync();
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int employeeId)
        {
            return await _context.Employees
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        }

        public async Task<(bool Success, string Message)> AddEmployeeAsync(Employee employee)
        {
            try
            {
                var exists = await _context.Employees.AnyAsync(e => e.EmployeeCode == employee.EmployeeCode);
                if (exists)
                    return (false, "Employee code already exists.");

                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();

                return (true, "Employee added successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> AddEmployeeWithUserAsync(
            Employee employee,
            string username,
            string password,
            string role)
        {
            try
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    var employeeExists = await _context.Employees.AnyAsync(e => e.EmployeeCode == employee.EmployeeCode);
                    if (employeeExists)
                    {
                        return (false, "Employee code already exists.");
                    }

                    var usernameExists = await _context.Users.AnyAsync(u => u.Username == username);
                    if (usernameExists)
                    {
                        return (false, "Username already exists.");
                    }

                    _context.Employees.Add(employee);
                    await _context.SaveChangesAsync();

                    var user = new User
                    {
                        Username = username,
                        Role = role,
                        FullName = employee.FullName,
                        Email = employee.Email,
                        Phone = employee.Phone,
                        Status = "active",
                        EmployeeId = employee.EmployeeId,
                        CreatedAt = DateTime.Now,
                        PasswordHash = PasswordHasher.HashPassword(password)
                    };

                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();

                    employee.UserId = user.UserId;
                    _context.Employees.Update(employee);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return (true, "Employee and account created successfully.");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateEmployeeAsync(Employee employee)
        {
            try
            {
                _context.Employees.Update(employee);
                await _context.SaveChangesAsync();

                return (true, "Employee updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            try
            {
                var employee = await _context.Employees.FindAsync(employeeId);
                if (employee == null) return false;

                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ATTENDANCE
        public async Task<List<Attendance>> GetAttendanceAsync(DateTime? startDate = null, DateTime? endDate = null, int? employeeId = null)
        {
            var query = _context.Attendances
                .Include(a => a.Employee)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(a => a.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(a => a.Date <= endDate.Value);

            if (employeeId.HasValue)
                query = query.Where(a => a.EmployeeId == employeeId.Value);

            return await query.OrderByDescending(a => a.Date).ToListAsync();
        }

        public async Task<(bool Success, string Message)> RecordAttendanceAsync(Attendance attendance)
        {
            try
            {
                // Check if attendance already exists for this employee and date
                var exists = await _context.Attendances
                    .AnyAsync(a => a.EmployeeId == attendance.EmployeeId && a.Date.Date == attendance.Date.Date);

                if (exists)
                {
                    // Update existing
                    var existing = await _context.Attendances
                        .FirstAsync(a => a.EmployeeId == attendance.EmployeeId && a.Date.Date == attendance.Date.Date);

                    existing.TimeIn = attendance.TimeIn;
                    existing.TimeOut = attendance.TimeOut;
                    existing.HoursWorked = attendance.HoursWorked;
                    existing.Status = attendance.Status;
                    existing.Notes = attendance.Notes;

                    _context.Attendances.Update(existing);
                }
                else
                {
                    _context.Attendances.Add(attendance);
                }

                await _context.SaveChangesAsync();
                return (true, "Attendance recorded successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public Task<decimal> CalculateHoursWorked(TimeSpan timeIn, TimeSpan timeOut)
        {
            var hours = (timeOut - timeIn).TotalHours;
            return Task.FromResult((decimal)Math.Max(0, hours));
        }

        // SCHEDULES
        public async Task<List<Schedule>> GetSchedulesAsync(DateTime? startDate = null, DateTime? endDate = null, int? employeeId = null)
        {
            var query = _context.Schedules
                .Include(s => s.Employee)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(s => s.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(s => s.Date <= endDate.Value);

            if (employeeId.HasValue)
                query = query.Where(s => s.EmployeeId == employeeId.Value);

            return await query.OrderBy(s => s.Date).ThenBy(s => s.ShiftStart).ToListAsync();
        }

        public async Task<(bool Success, string Message)> AddScheduleAsync(Schedule schedule)
        {
            try
            {
                var leaveService = new LeaveService(_context);
                var isOnLeave = await leaveService.IsEmployeeOnLeaveAsync(schedule.EmployeeId, schedule.Date.Date);
                if (isOnLeave)
                    return (false, "Cannot set schedule for this employee on this date because he/she is on approved leave.");

                // Check for conflicts for this employee on the same date
                var conflict = await _context.Schedules
                    .AnyAsync(s => s.EmployeeId == schedule.EmployeeId &&
                                  s.Date.Date == schedule.Date.Date &&
                                  s.Status != "cancelled");

                if (conflict)
                    return (false, "Employee already has a schedule for this date.");

                // Check if another employee already has the exact same shift (same date, time range, and branch)
                var sharedShiftConflict = await _context.Schedules
                    .AnyAsync(s => s.EmployeeId != schedule.EmployeeId &&
                                   s.Date.Date == schedule.Date.Date &&
                                   s.ShiftStart == schedule.ShiftStart &&
                                   s.ShiftEnd == schedule.ShiftEnd &&
                                   s.Branch == schedule.Branch &&
                                   s.Status != "cancelled");

                if (sharedShiftConflict)
                    return (false, "This shift (time range) is already assigned to another employee on this date.");

                _context.Schedules.Add(schedule);
                await _context.SaveChangesAsync();

                return (true, "Schedule added successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateScheduleAsync(Schedule schedule)
        {
            try
            {
                var leaveService = new LeaveService(_context);
                var isOnLeave = await leaveService.IsEmployeeOnLeaveAsync(schedule.EmployeeId, schedule.Date.Date);
                if (isOnLeave)
                    return (false, "Cannot update schedule for this employee on this date because he/she is on approved leave.");

                // Prevent two employees from sharing the exact same shift (same date, time range, and branch)
                var sharedShiftConflict = await _context.Schedules
                    .AnyAsync(s => s.ScheduleId != schedule.ScheduleId &&
                                   s.EmployeeId != schedule.EmployeeId &&
                                   s.Date.Date == schedule.Date.Date &&
                                   s.ShiftStart == schedule.ShiftStart &&
                                   s.ShiftEnd == schedule.ShiftEnd &&
                                   s.Branch == schedule.Branch &&
                                   s.Status != "cancelled");

                if (sharedShiftConflict)
                    return (false, "This shift (time range) is already assigned to another employee on this date.");

                _context.Schedules.Update(schedule);
                await _context.SaveChangesAsync();

                return (true, "Schedule updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<bool> DeleteScheduleAsync(int scheduleId)
        {
            try
            {
                var schedule = await _context.Schedules.FindAsync(scheduleId);
                if (schedule == null) return false;

                _context.Schedules.Remove(schedule);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetActiveEmployeeCountAsync()
        {
            return await _context.Employees.CountAsync(e => e.Status == "active");
        }

        // TIME CLOCK METHODS
        public async Task<Schedule?> GetTodayScheduleAsync(int employeeId)
        {
            var today = DateTime.Today;
            return await _context.Schedules
                .Include(s => s.Employee)
                .FirstOrDefaultAsync(s => s.EmployeeId == employeeId && 
                                         s.Date.Date == today &&
                                         s.Status == "scheduled");
        }

        public async Task<Attendance?> GetTodayAttendanceAsync(int employeeId)
        {
            var today = DateTime.Today;
            return await _context.Attendances
                .Include(a => a.Employee)
                .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && 
                                         a.Date.Date == today);
        }

        public async Task<(bool Success, string Message, Attendance? Attendance)> ClockInAsync(int employeeId)
        {
            try
            {
                var today = DateTime.Today;
                var now = DateTime.Now;

                // Check if already clocked in
                var existingAttendance = await GetTodayAttendanceAsync(employeeId);
                if (existingAttendance != null && existingAttendance.TimeIn.HasValue)
                {
                    return (false, "You have already clocked in today.", existingAttendance);
                }

                // Get today's schedule
                var schedule = await GetTodayScheduleAsync(employeeId);
                if (schedule == null)
                {
                    return (false, "You don't have a scheduled shift for today.", null);
                }

                // Check if too early (more than 30 minutes before shift)
                var currentTime = now.TimeOfDay;
                var shiftStart = schedule.ShiftStart;
                var thirtyMinutesBefore = shiftStart.Add(TimeSpan.FromMinutes(-30));
                
                if (currentTime < thirtyMinutesBefore)
                {
                    return (false, $"You can only clock in starting from {thirtyMinutesBefore:hh\\:mm}.", null);
                }

                // Determine if late
                bool isLate = currentTime > shiftStart.Add(TimeSpan.FromMinutes(15));
                string status = isLate ? "late" : "present";

                // Create or update attendance
                if (existingAttendance == null)
                {
                    existingAttendance = new Attendance
                    {
                        EmployeeId = employeeId,
                        Date = today,
                        TimeIn = currentTime,
                        Status = status,
                        Notes = isLate ? $"Clocked in late at {currentTime:hh\\:mm\\:ss}" : null
                    };
                    _context.Attendances.Add(existingAttendance);
                }
                else
                {
                    existingAttendance.TimeIn = currentTime;
                    existingAttendance.Status = status;
                    existingAttendance.Notes = isLate ? $"Clocked in late at {currentTime:hh\\:mm\\:ss}" : null;
                    _context.Attendances.Update(existingAttendance);
                }

                await _context.SaveChangesAsync();

                string message = isLate 
                    ? $"⚠️ Clocked in late at {currentTime:hh\\:mm}. Scheduled time was {shiftStart:hh\\:mm}."
                    : $"✅ Clocked in successfully at {currentTime:hh\\:mm}.";

                return (true, message, existingAttendance);
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}", null);
            }
        }

        public async Task<(bool Success, string Message, Attendance? Attendance)> ClockOutAsync(int employeeId)
        {
            try
            {
                var today = DateTime.Today;
                var now = DateTime.Now;

                // Check if clocked in
                var attendance = await GetTodayAttendanceAsync(employeeId);
                if (attendance == null || !attendance.TimeIn.HasValue)
                {
                    return (false, "You haven't clocked in yet today.", null);
                }

                if (attendance.TimeOut.HasValue)
                {
                    return (false, "You have already clocked out today.", attendance);
                }

                // Get today's schedule
                var schedule = await GetTodayScheduleAsync(employeeId);
                var currentTime = now.TimeOfDay;

                // Calculate hours worked
                var hoursWorked = await CalculateHoursWorked(attendance.TimeIn.Value, currentTime);
                attendance.TimeOut = currentTime;
                attendance.HoursWorked = hoursWorked;

                // Check if early out
                if (schedule != null)
                {
                    var shiftEnd = schedule.ShiftEnd;
                    bool isEarlyOut = currentTime < shiftEnd.Add(TimeSpan.FromMinutes(-15));
                    
                    if (isEarlyOut)
                    {
                        var note = $"Clocked out early at {currentTime:hh\\:mm\\:ss}. Scheduled until {shiftEnd:hh\\:mm}.";
                        attendance.Notes = string.IsNullOrEmpty(attendance.Notes) 
                            ? note 
                            : attendance.Notes + " " + note;
                    }

                    // Calculate overtime
                    if (currentTime > shiftEnd)
                    {
                        var overtimeHours = (currentTime - shiftEnd).TotalHours;
                        attendance.Notes = string.IsNullOrEmpty(attendance.Notes)
                            ? $"Overtime: {overtimeHours:F2} hours"
                            : attendance.Notes + $" Overtime: {overtimeHours:F2} hours";
                    }
                }

                _context.Attendances.Update(attendance);
                await _context.SaveChangesAsync();

                string message = $"✅ Clocked out at {currentTime:hh\\:mm}. Total hours: {hoursWorked:F2}";
                return (true, message, attendance);
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}", null);
            }
        }

        public async Task<bool> IsEmployeeClockedInAsync(int employeeId)
        {
            var attendance = await GetTodayAttendanceAsync(employeeId);
            return attendance != null && attendance.TimeIn.HasValue && !attendance.TimeOut.HasValue;
        }

        public async Task<List<Attendance>> GetAttendanceByEmployeeAsync(int employeeId, DateTime startDate, DateTime endDate)
        {
            return await _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.EmployeeId == employeeId && 
                           a.Date >= startDate && 
                           a.Date <= endDate)
                .OrderByDescending(a => a.Date)
                .ToListAsync();
        }

        public async Task<List<Schedule>> GetSchedulesByEmployeeAsync(int employeeId, DateTime startDate, DateTime endDate)
        {
            return await _context.Schedules
                .Include(s => s.Employee)
                .Where(s => s.EmployeeId == employeeId && 
                           s.Date >= startDate && 
                           s.Date <= endDate)
                .OrderBy(s => s.Date)
                .ToListAsync();
        }

        public async Task<List<DtrSummary>> GetDtrSummaryAsync(int employeeId, DateTime startDate, DateTime endDate)
        {
            if (endDate.Date < startDate.Date)
            {
                throw new ArgumentException("End date cannot be earlier than start date.");
            }

            startDate = startDate.Date;
            endDate = endDate.Date;

            var attendanceRecords = await GetAttendanceByEmployeeAsync(employeeId, startDate, endDate);
            var scheduleRecords = await GetSchedulesByEmployeeAsync(employeeId, startDate, endDate);

            // Pre-load approved leaves for the employee within the range
            var leaveService = new LeaveService(_context);
            var approvedLeaves = await leaveService.GetLeaveRequestsAsync(employeeId, "approved");

            // Load payroll settings to get grace period and hourly rate
            var payrollSettingsService = new PayrollSettingsService();
            var settings = payrollSettingsService.GetSettings();

            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
            decimal hourlyRate = 0m;
            if (employee != null && employee.Salary > 0)
            {
                var monthlyHours = settings.WorkingDaysPerMonth * settings.WorkingHoursPerDay;
                if (monthlyHours > 0)
                {
                    hourlyRate = employee.Salary / monthlyHours;
                }
            }

            var attendanceByDate = attendanceRecords
                .GroupBy(a => a.Date.Date)
                .ToDictionary(g => g.Key, g => g.First());

            var scheduleByDate = scheduleRecords
                .GroupBy(s => s.Date.Date)
                .ToDictionary(g => g.Key, g => g.First());

            var result = new List<DtrSummary>();

            for (var current = startDate; current <= endDate; current = current.AddDays(1))
            {
                attendanceByDate.TryGetValue(current, out var attendance);
                scheduleByDate.TryGetValue(current, out var schedule);

                bool isWeekend = current.DayOfWeek == DayOfWeek.Saturday || current.DayOfWeek == DayOfWeek.Sunday;
                bool onLeave = approvedLeaves.Any(lr => current >= lr.StartDate.Date && current <= lr.EndDate.Date);

                var summary = new DtrSummary
                {
                    Date = current,
                    ScheduledIn = schedule?.ShiftStart,
                    ScheduledOut = schedule?.ShiftEnd,
                    TimeIn = attendance?.TimeIn,
                    TimeOut = attendance?.TimeOut,
                    HoursWorked = attendance?.HoursWorked ?? 0m,
                    Status = attendance?.Status ?? (schedule != null ? "absent" : "no_schedule"),
                    IsRestDay = schedule == null && isWeekend,
                    IsHoliday = false,
                    DailyTimeBasedDeduction = 0m,
                    DailyAbsenceDeduction = 0m
                };

                // Override status for leave and rest days
                if (onLeave)
                {
                    summary.Status = "on_leave";
                }
                else if (summary.IsRestDay && schedule == null && attendance == null)
                {
                    summary.Status = "rest_day";
                }

                // Late calculation with grace period
                if (!onLeave && schedule != null && attendance != null && attendance.TimeIn.HasValue)
                {
                    var rawLateMinutes = (int)Math.Round((attendance.TimeIn.Value - schedule.ShiftStart).TotalMinutes);
                    rawLateMinutes = Math.Max(0, rawLateMinutes);

                    int adjustedLate = 0;
                    if (rawLateMinutes > settings.LateGraceMinutes)
                    {
                        adjustedLate = rawLateMinutes - settings.LateGraceMinutes;
                    }

                    summary.LateMinutes = adjustedLate;
                }

                // Undertime and overtime
                if (!onLeave && schedule != null && attendance != null && attendance.TimeOut.HasValue)
                {
                    var undertimeMinutes = (int)Math.Round(Math.Max(0, (schedule.ShiftEnd - attendance.TimeOut.Value).TotalMinutes));
                    summary.UndertimeMinutes = undertimeMinutes;

                    var overtimeHours = Math.Max(0, (attendance.TimeOut.Value - schedule.ShiftEnd).TotalHours);
                    summary.OvertimeHours = (decimal)overtimeHours;
                }
                else if (!onLeave && schedule == null && attendance != null && attendance.TimeIn.HasValue && attendance.TimeOut.HasValue)
                {
                    var totalHours = Math.Max(0, (attendance.TimeOut.Value - attendance.TimeIn.Value).TotalHours);
                    summary.HoursWorked = (decimal)totalHours;

                    if (totalHours > 8)
                    {
                        summary.OvertimeHours = (decimal)(totalHours - 8);
                    }
                }

                summary.IsAbsent = !onLeave &&
                                   schedule != null &&
                                   (attendance == null || attendance.Status == "absent");

                // Per-day monetary deductions (approximate) based on hourly rate
                if (!onLeave && schedule != null && hourlyRate > 0 && settings.WorkingHoursPerDay > 0)
                {
                    decimal expectedHours = settings.WorkingHoursPerDay;

                    decimal regularHours = summary.HoursWorked;
                    if (summary.OvertimeHours > 0)
                    {
                        regularHours -= summary.OvertimeHours;
                        if (regularHours < 0)
                            regularHours = 0;
                    }

                    if (regularHours > settings.WorkingHoursPerDay)
                        regularHours = settings.WorkingHoursPerDay;

                    if (summary.IsAbsent)
                    {
                        summary.DailyAbsenceDeduction = hourlyRate * expectedHours;
                    }
                    else
                    {
                        decimal shortfall = expectedHours - regularHours;
                        if (shortfall > 0)
                        {
                            summary.DailyTimeBasedDeduction = hourlyRate * shortfall;
                        }
                    }
                }

                result.Add(summary);
            }

            return result;
        }
    }
}
