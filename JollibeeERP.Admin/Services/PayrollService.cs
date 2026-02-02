using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JollibeeERP.Models;

namespace JollibeeERP.Services
{
    public class PayrollService
    {
        private readonly DatabaseContext _context;
        private readonly PayrollSettingsService _settingsService = new PayrollSettingsService();

        public PayrollService(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<List<Payroll>> GetAllPayrollsAsync()
        {
            return await _context.Payrolls
                .Include(p => p.Employee)
                .OrderByDescending(p => p.PeriodEnd)
                .ToListAsync();
        }

        public async Task<(bool Success, string Message, Payroll? Payroll)> GeneratePayrollAsync(
            int employeeId,
            DateTime periodStart,
            DateTime periodEnd)
        {
            try
            {
                var employee = await _context.Employees.FindAsync(employeeId);
                if (employee == null)
                    return (false, "Employee not found.", null);

                if (periodEnd < periodStart)
                    return (false, "Period end date cannot be earlier than start date.", null);

                // Check if payroll already exists for this period
                var exists = await _context.Payrolls.AnyAsync(p =>
                    p.EmployeeId == employeeId &&
                    p.PeriodStart == periodStart &&
                    p.PeriodEnd == periodEnd);

                if (exists)
                    return (false, "Payroll already exists for this period.", null);

                // Calculate payroll using DTR summary for the period
                var settings = _settingsService.GetSettings();

                var employeeService = new EmployeeService(_context);
                var dtrSummary = await employeeService.GetDtrSummaryAsync(employeeId, periodStart.Date, periodEnd.Date);

                decimal regularHours = 0m;
                decimal overtimeHours = 0m;
                int scheduledDays = 0;

                foreach (var day in dtrSummary)
                {
                    // Skip approved leave days entirely from scheduled expectations
                    if (string.Equals(day.Status, "on_leave", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (day.ScheduledIn.HasValue || day.ScheduledOut.HasValue)
                    {
                        scheduledDays++;
                    }

                    decimal dailyHours = day.HoursWorked;
                    if (dailyHours <= 0)
                        continue;

                    // Split daily hours into regular vs overtime based on DTR summary
                    decimal dailyOvertime = day.OvertimeHours;
                    if (dailyOvertime < 0)
                        dailyOvertime = 0;

                    decimal dailyRegular = dailyHours - dailyOvertime;
                    if (dailyRegular < 0)
                        dailyRegular = 0;

                    // Optional cap of regular hours per day based on settings
                    if (dailyRegular > settings.WorkingHoursPerDay)
                        dailyRegular = settings.WorkingHoursPerDay;

                    regularHours += dailyRegular;
                    overtimeHours += dailyOvertime;
                }

                decimal monthlyHours = settings.WorkingDaysPerMonth * settings.WorkingHoursPerDay;
                decimal hourlyRate = employee.Salary > 0 && monthlyHours > 0
                    ? employee.Salary / monthlyHours
                    : 0m;

                decimal otMultiplier = settings.OTRate;
                decimal deductionRate = settings.TotalDeductionRate / 100m;

                // Regular and overtime pay based on actual hours worked
                decimal regularPayActual = hourlyRate * regularHours;
                decimal overtimePay = hourlyRate * otMultiplier * overtimeHours;

                // Expected regular hours based on scheduled days
                decimal expectedRegularHours = scheduledDays * settings.WorkingHoursPerDay;
                decimal expectedRegularPay = hourlyRate * expectedRegularHours;

                // Time-based deduction (lates, undertime, absences) as loss from expected pay
                decimal timeBasedDeduction = Math.Max(0m, expectedRegularPay - regularPayActual);

                // Statutory deductions based on actual gross pay
                decimal statutoryDeductions = (regularPayActual + overtimePay) * deductionRate;

                // Total deductions for storage and reporting
                decimal totalDeductions = timeBasedDeduction + statutoryDeductions;

                // Net pay remains consistent with calculation based on actual hours
                decimal netPay = regularPayActual + overtimePay - statutoryDeductions;

                var payroll = new Payroll
                {
                    EmployeeId = employeeId,
                    PeriodStart = periodStart.Date,
                    PeriodEnd = periodEnd.Date,
                    BasicSalary = expectedRegularPay,
                    Benefits = overtimePay,
                    Deductions = totalDeductions,
                    NetPay = netPay,
                    Status = "pending"
                };

                _context.Payrolls.Add(payroll);
                await _context.SaveChangesAsync();

                return (true, "Payroll generated successfully.", payroll);
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}", null);
            }
        }

        public async Task<bool> UpdatePayrollStatusAsync(int payrollId, string status, DateTime? paymentDate = null)
        {
            try
            {
                var payroll = await _context.Payrolls.FindAsync(payrollId);
                if (payroll == null) return false;

                payroll.Status = status;
                if (paymentDate.HasValue)
                    payroll.PaymentDate = paymentDate.Value;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
