using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JollibeeERP.Models;

namespace JollibeeERP.Services
{
    public class LeaveService
    {
        private readonly DatabaseContext _context;

        public LeaveService(DatabaseContext context)
        {
            _context = context;
        }

        // LEAVE REQUESTS
        public async Task<List<LeaveRequest>> GetLeaveRequestsAsync(int? employeeId = null, string? status = null)
        {
            var query = _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Include(lr => lr.Reviewer)
                .AsQueryable();

            if (employeeId.HasValue)
                query = query.Where(lr => lr.EmployeeId == employeeId.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(lr => lr.Status == status);

            return await query.OrderByDescending(lr => lr.CreatedAt).ToListAsync();
        }

        public async Task<LeaveRequest?> GetLeaveRequestByIdAsync(int leaveRequestId)
        {
            return await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Include(lr => lr.Reviewer)
                .FirstOrDefaultAsync(lr => lr.LeaveRequestId == leaveRequestId);
        }

        public async Task<(bool Success, string Message)> SubmitLeaveRequestAsync(LeaveRequest leaveRequest)
        {
            try
            {
                // Validate dates
                if (leaveRequest.EndDate < leaveRequest.StartDate)
                    return (false, "End date cannot be before start date.");

                if (leaveRequest.StartDate < DateTime.Today)
                    return (false, "Cannot request leave for past dates.");

                // Check leave balance
                var balance = await GetLeaveBalanceAsync(leaveRequest.EmployeeId, DateTime.Now.Year);
                if (balance == null)
                {
                    // Create balance if doesn't exist
                    balance = new LeaveBalance
                    {
                        EmployeeId = leaveRequest.EmployeeId,
                        Year = DateTime.Now.Year
                    };
                    _context.LeaveBalances.Add(balance);
                    await _context.SaveChangesAsync();
                }

                if (!balance.HasSufficientBalance(leaveRequest.LeaveType, leaveRequest.DaysCount))
                {
                    var remaining = balance.GetRemainingByType(leaveRequest.LeaveType);
                    return (false, $"Insufficient leave balance. You have {remaining} days remaining for {leaveRequest.LeaveType} leave.");
                }

                // Check for overlapping leave
                var hasOverlap = await _context.LeaveRequests
                    .AnyAsync(lr => lr.EmployeeId == leaveRequest.EmployeeId &&
                                   lr.Status == "approved" &&
                                   ((leaveRequest.StartDate >= lr.StartDate && leaveRequest.StartDate <= lr.EndDate) ||
                                    (leaveRequest.EndDate >= lr.StartDate && leaveRequest.EndDate <= lr.EndDate) ||
                                    (leaveRequest.StartDate <= lr.StartDate && leaveRequest.EndDate >= lr.EndDate)));

                if (hasOverlap)
                    return (false, "You already have approved leave during this period.");

                _context.LeaveRequests.Add(leaveRequest);
                await _context.SaveChangesAsync();

                return (true, "Leave request submitted successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> ApproveLeaveRequestAsync(int leaveRequestId, int reviewedBy, string? notes = null)
        {
            try
            {
                var leaveRequest = await GetLeaveRequestByIdAsync(leaveRequestId);
                if (leaveRequest == null)
                    return (false, "Leave request not found.");

                if (leaveRequest.Status != "pending")
                    return (false, "Only pending requests can be approved.");

                // Update leave balance
                var balance = await GetLeaveBalanceAsync(leaveRequest.EmployeeId, DateTime.Now.Year);
                if (balance == null)
                    return (false, "Leave balance not found.");

                // Deduct from balance
                switch (leaveRequest.LeaveType.ToLower())
                {
                    case "sick":
                        balance.SickLeaveUsed += leaveRequest.DaysCount;
                        break;
                    case "vacation":
                        balance.VacationLeaveUsed += leaveRequest.DaysCount;
                        break;
                    case "emergency":
                        balance.EmergencyLeaveUsed += leaveRequest.DaysCount;
                        break;
                    case "personal":
                        balance.PersonalLeaveUsed += leaveRequest.DaysCount;
                        break;
                }

                leaveRequest.Status = "approved";
                leaveRequest.ReviewedBy = reviewedBy;
                leaveRequest.ReviewNotes = notes;
                leaveRequest.ReviewedAt = DateTime.Now;
                leaveRequest.UpdatedAt = DateTime.Now;

                _context.LeaveRequests.Update(leaveRequest);
                _context.LeaveBalances.Update(balance);
                await _context.SaveChangesAsync();

                return (true, "Leave request approved successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> RejectLeaveRequestAsync(int leaveRequestId, int reviewedBy, string? notes = null)
        {
            try
            {
                var leaveRequest = await GetLeaveRequestByIdAsync(leaveRequestId);
                if (leaveRequest == null)
                    return (false, "Leave request not found.");

                if (leaveRequest.Status != "pending")
                    return (false, "Only pending requests can be rejected.");

                leaveRequest.Status = "rejected";
                leaveRequest.ReviewedBy = reviewedBy;
                leaveRequest.ReviewNotes = notes;
                leaveRequest.ReviewedAt = DateTime.Now;
                leaveRequest.UpdatedAt = DateTime.Now;

                _context.LeaveRequests.Update(leaveRequest);
                await _context.SaveChangesAsync();

                return (true, "Leave request rejected.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        // LEAVE BALANCES
        public async Task<LeaveBalance?> GetLeaveBalanceAsync(int employeeId, int year)
        {
            return await _context.LeaveBalances
                .Include(lb => lb.Employee)
                .FirstOrDefaultAsync(lb => lb.EmployeeId == employeeId && lb.Year == year);
        }

        public async Task<List<LeaveBalance>> GetAllLeaveBalancesAsync(int year)
        {
            return await _context.LeaveBalances
                .Include(lb => lb.Employee)
                .Where(lb => lb.Year == year)
                .OrderBy(lb => lb.Employee.LastName)
                .ToListAsync();
        }

        public async Task<(bool Success, string Message)> InitializeLeaveBalanceAsync(int employeeId, int year)
        {
            try
            {
                var existing = await GetLeaveBalanceAsync(employeeId, year);
                if (existing != null)
                    return (false, "Leave balance already exists for this year.");

                var balance = new LeaveBalance
                {
                    EmployeeId = employeeId,
                    Year = year
                };

                _context.LeaveBalances.Add(balance);
                await _context.SaveChangesAsync();

                return (true, "Leave balance initialized successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        // STATISTICS
        public async Task<int> GetPendingLeaveRequestsCountAsync()
        {
            return await _context.LeaveRequests.CountAsync(lr => lr.Status == "pending");
        }

        public async Task<List<LeaveRequest>> GetUpcomingLeavesAsync(int days = 7)
        {
            var startDate = DateTime.Today;
            var endDate = DateTime.Today.AddDays(days);

            return await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Where(lr => lr.Status == "approved" &&
                            lr.StartDate >= startDate &&
                            lr.StartDate <= endDate)
                .OrderBy(lr => lr.StartDate)
                .ToListAsync();
        }

        public async Task<bool> IsEmployeeOnLeaveAsync(int employeeId, DateTime date)
        {
            return await _context.LeaveRequests
                .AnyAsync(lr => lr.EmployeeId == employeeId &&
                               lr.Status == "approved" &&
                               date >= lr.StartDate &&
                               date <= lr.EndDate);
        }
    }
}
