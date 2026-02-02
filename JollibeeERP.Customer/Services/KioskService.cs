using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JollibeeERP.Models;

namespace JollibeeERP.Services
{
    public class KioskService
    {
        private readonly DatabaseContext _context;

        public KioskService(DatabaseContext context)
        {
            _context = context;
        }

        // KIOSK TERMINALS
        public async Task<List<KioskTerminal>> GetAllKiosksAsync()
        {
            return await _context.KioskTerminals
                .OrderBy(k => k.KioskCode)
                .ToListAsync();
        }

        public async Task<KioskTerminal?> GetKioskByIdAsync(int kioskId)
        {
            return await _context.KioskTerminals.FindAsync(kioskId);
        }

        public async Task<(bool Success, string Message)> RegisterKioskAsync(KioskTerminal kiosk)
        {
            try
            {
                var exists = await _context.KioskTerminals.AnyAsync(k => k.KioskCode == kiosk.KioskCode);
                if (exists)
                    return (false, "Kiosk code already exists.");

                kiosk.CreatedAt = DateTime.Now;
                kiosk.UpdatedAt = DateTime.Now;
                kiosk.Status = "offline";
                kiosk.TotalOrdersToday = 0;
                kiosk.TotalRevenueToday = 0;
                kiosk.UptimePercentage = 100;

                _context.KioskTerminals.Add(kiosk);
                await _context.SaveChangesAsync();

                return (true, "Kiosk registered successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateKioskStatusAsync(int kioskId, string status)
        {
            try
            {
                var kiosk = await _context.KioskTerminals.FindAsync(kioskId);
                if (kiosk == null)
                    return (false, "Kiosk not found.");

                kiosk.Status = status;
                kiosk.LastHeartbeat = DateTime.Now;
                kiosk.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return (true, "Kiosk status updated.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task UpdateKioskHeartbeatAsync(int kioskId)
        {
            var kiosk = await _context.KioskTerminals.FindAsync(kioskId);
            if (kiosk != null)
            {
                kiosk.LastHeartbeat = DateTime.Now;
                kiosk.Status = "online";
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Dictionary<string, object>> GetKioskStatisticsAsync()
        {
            var kiosks = await _context.KioskTerminals.ToListAsync();
            var today = DateTime.Today;

            var totalKiosks = kiosks.Count;
            var onlineKiosks = kiosks.Count(k => k.Status == "online");
            var totalOrdersToday = kiosks.Sum(k => k.TotalOrdersToday);
            var totalRevenueToday = kiosks.Sum(k => k.TotalRevenueToday);
            var avgOrderValue = totalOrdersToday > 0 ? totalRevenueToday / totalOrdersToday : 0;

            return new Dictionary<string, object>
            {
                ["TotalKiosks"] = totalKiosks,
                ["OnlineKiosks"] = onlineKiosks,
                ["TotalOrdersToday"] = totalOrdersToday,
                ["TotalRevenueToday"] = totalRevenueToday,
                ["AverageOrderValue"] = avgOrderValue
            };
        }

        public async Task<List<object>> GetKioskPerformanceAsync(DateTime? date = null)
        {
            var targetDate = date ?? DateTime.Today;
            var kiosks = await _context.KioskTerminals.ToListAsync();

            return kiosks.Select(k => new
            {
                k.KioskId,
                k.KioskCode,
                k.Location,
                k.Status,
                OrdersToday = k.TotalOrdersToday,
                RevenueToday = k.TotalRevenueToday,
                k.UptimePercentage,
                k.AvgOrderTime
            }).Cast<object>().ToList();
        }

        public async Task RecordKioskOrderAsync(int kioskId, decimal orderAmount)
        {
            var kiosk = await _context.KioskTerminals.FindAsync(kioskId);
            if (kiosk != null)
            {
                kiosk.TotalOrdersToday++;
                kiosk.TotalRevenueToday += orderAmount;
                kiosk.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task ResetDailyStatisticsAsync()
        {
            var kiosks = await _context.KioskTerminals.ToListAsync();
            foreach (var kiosk in kiosks)
            {
                kiosk.TotalOrdersToday = 0;
                kiosk.TotalRevenueToday = 0;
            }
            await _context.SaveChangesAsync();
        }

        // TRANSACTIONS
        public async Task<List<Transaction>> GetAllTransactionsAsync(DateTime? startDate = null, DateTime? endDate = null, int? kioskId = null)
        {
            var query = _context.Transactions
                .Include(t => t.Order)
                .Include(t => t.Kiosk)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(t => t.TransactionDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.TransactionDate <= endDate.Value);

            if (kioskId.HasValue)
                query = query.Where(t => t.KioskId == kioskId.Value);

            return await query.OrderByDescending(t => t.TransactionDate).ToListAsync();
        }

        public async Task<(bool Success, string Message)> RecordTransactionAsync(Transaction transaction)
        {
            try
            {
                transaction.CreatedAt = DateTime.Now;
                transaction.TransactionDate = DateTime.Now;

                _context.Transactions.Add(transaction);
                await _context.SaveChangesAsync();

                // Update kiosk statistics if kiosk is specified
                if (transaction.KioskId.HasValue)
                {
                    await RecordKioskOrderAsync(transaction.KioskId.Value, transaction.Amount);
                }

                return (true, "Transaction recorded successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<Dictionary<string, object>> GetTransactionSummaryAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var transactions = await GetAllTransactionsAsync(startDate, endDate);

            var totalTransactions = transactions.Count;
            var totalRevenue = transactions.Where(t => t.Status == "completed").Sum(t => t.Amount);

            var paymentMethodBreakdown = transactions
                .Where(t => t.Status == "completed")
                .GroupBy(t => t.PaymentMethod)
                .Select(g => new
                {
                    Method = g.Key,
                    Count = g.Count(),
                    Amount = g.Sum(t => t.Amount)
                })
                .ToList();

            return new Dictionary<string, object>
            {
                ["TotalTransactions"] = totalTransactions,
                ["TotalRevenue"] = totalRevenue,
                ["PaymentMethodBreakdown"] = paymentMethodBreakdown
            };
        }
    }
}
