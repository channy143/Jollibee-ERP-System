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

                // Check if payroll already exists for this period
                var exists = await _context.Payrolls.AnyAsync(p =>
                    p.EmployeeId == employeeId &&
                    p.PeriodStart == periodStart &&
                    p.PeriodEnd == periodEnd);

                if (exists)
                    return (false, "Payroll already exists for this period.", null);

                // Calculate payroll
                // Formula: Net Pay = Basic Salary + (Basic × 0.15) - (Basic × 0.12)
                decimal basicSalary = employee.Salary;
                decimal benefits = basicSalary * 0.15m; // 15% benefits
                decimal deductions = basicSalary * 0.12m; // 12% deductions
                decimal netPay = basicSalary + benefits - deductions;

                var payroll = new Payroll
                {
                    EmployeeId = employeeId,
                    PeriodStart = periodStart,
                    PeriodEnd = periodEnd,
                    BasicSalary = basicSalary,
                    Benefits = benefits,
                    Deductions = deductions,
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
