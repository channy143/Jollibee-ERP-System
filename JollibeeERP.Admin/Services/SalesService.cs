using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JollibeeERP.Models;

namespace JollibeeERP.Services
{
    public class SalesService
    {
        private readonly DatabaseContext _context;

        public SalesService(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<Dictionary<string, object>> GetSalesReportAsync(DateTime startDate, DateTime endDate, string? reportType = null)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate && o.Status == "completed")
                .ToListAsync();

            var totalSales = orders.Sum(o => o.Total);
            var totalOrders = orders.Count;
            var avgOrderValue = totalOrders > 0 ? totalSales / totalOrders : 0;

            // Category breakdown
            var categoryBreakdown = orders
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => oi.MenuItem?.Category ?? "Unknown")
                .Select(g => new
                {
                    Category = g.Key,
                    Sales = g.Sum(oi => oi.Subtotal),
                    Orders = g.Count()
                })
                .OrderByDescending(x => x.Sales)
                .ToList();

            // Top selling items
            var topItems = orders
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => new { oi.MenuItemId, oi.MenuItem?.Name })
                .Select(g => new
                {
                    ItemName = g.Key.Name ?? "Unknown",
                    Quantity = g.Sum(oi => oi.Quantity),
                    Revenue = g.Sum(oi => oi.Subtotal)
                })
                .OrderByDescending(x => x.Revenue)
                .Take(10)
                .ToList();

            // Payment method breakdown
            var paymentBreakdown = orders
                .GroupBy(o => o.PaymentMethod)
                .Select(g => new
                {
                    Method = g.Key,
                    Count = g.Count(),
                    Amount = g.Sum(o => o.Total)
                })
                .ToList();

            return new Dictionary<string, object>
            {
                ["TotalSales"] = totalSales,
                ["TotalOrders"] = totalOrders,
                ["AverageOrderValue"] = avgOrderValue,
                ["CategoryBreakdown"] = categoryBreakdown,
                ["TopSellingItems"] = topItems,
                ["PaymentBreakdown"] = paymentBreakdown,
                ["StartDate"] = startDate,
                ["EndDate"] = endDate
            };
        }

        public async Task<List<object>> GetSalesTrendAsync(DateTime startDate, DateTime endDate, string period = "daily")
        {
            var orders = await _context.Orders
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate && o.Status == "completed")
                .ToListAsync();

            if (period == "daily")
            {
                return orders
                    .GroupBy(o => o.CreatedAt.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Sales = g.Sum(o => o.Total),
                        Orders = g.Count()
                    })
                    .OrderBy(x => x.Date)
                    .Cast<object>()
                    .ToList();
            }
            else if (period == "weekly")
            {
                return orders
                    .GroupBy(o => new
                    {
                        Year = o.CreatedAt.Year,
                        Week = System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                            o.CreatedAt,
                            System.Globalization.CalendarWeekRule.FirstDay,
                            DayOfWeek.Monday)
                    })
                    .Select(g => new
                    {
                        Period = $"{g.Key.Year}-W{g.Key.Week}",
                        Sales = g.Sum(o => o.Total),
                        Orders = g.Count()
                    })
                    .Cast<object>()
                    .ToList();
            }
            else // monthly
            {
                return orders
                    .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
                    .Select(g => new
                    {
                        Period = $"{g.Key.Year}-{g.Key.Month:D2}",
                        Sales = g.Sum(o => o.Total),
                        Orders = g.Count()
                    })
                    .Cast<object>()
                    .ToList();
            }
        }

        public async Task<Dictionary<string, decimal>> GetDashboardStatisticsAsync()
        {
            var today = DateTime.Today;
            var thisMonth = new DateTime(today.Year, today.Month, 1);

            var todayOrders = await _context.Orders
                .Where(o => o.CreatedAt.Date == today && o.Status == "completed")
                .ToListAsync();

            var monthOrders = await _context.Orders
                .Where(o => o.CreatedAt >= thisMonth && o.Status == "completed")
                .ToListAsync();

            return new Dictionary<string, decimal>
            {
                ["TodaySales"] = todayOrders.Sum(o => o.Total),
                ["TodayOrders"] = todayOrders.Count,
                ["MonthSales"] = monthOrders.Sum(o => o.Total),
                ["MonthOrders"] = monthOrders.Count,
                ["AverageOrderValue"] = todayOrders.Any() ? todayOrders.Average(o => o.Total) : 0
            };
        }

        public async Task<List<object>> GetHourlySalesAsync(DateTime date)
        {
            var orders = await _context.Orders
                .Where(o => o.CreatedAt.Date == date.Date && o.Status == "completed")
                .ToListAsync();

            return orders
                .GroupBy(o => o.CreatedAt.Hour)
                .Select(g => new
                {
                    Hour = g.Key,
                    Sales = g.Sum(o => o.Total),
                    Orders = g.Count()
                })
                .OrderBy(x => x.Hour)
                .Cast<object>()
                .ToList();
        }

        public async Task<Dictionary<string, decimal>> GetSalesStatisticsAsync(DateTime startDate, DateTime endDate)
        {
            // Use a new context to avoid DataReader conflicts
            using (var context = new DatabaseContext())
            {
                var orders = await context.Orders
                    .Where(o => o.CreatedAt >= startDate && o.CreatedAt < endDate && o.Status == "completed")
                    .AsNoTracking()
                    .ToListAsync();

                var totalSales = orders.Sum(o => o.Total);
                var totalOrders = orders.Count;
                var avgOrderValue = totalOrders > 0 ? totalSales / totalOrders : 0;

                return new Dictionary<string, decimal>
                {
                    { "total_sales", totalSales },
                    { "total_orders", totalOrders },
                    { "avg_order_value", avgOrderValue }
                };
            }
        }

        public async Task<List<ProductSalesSummary>> GetProductSalesForDateAsync(DateTime date)
        {
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);

            using (var context = new DatabaseContext())
            {
                var orders = await context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                    .Where(o => o.CreatedAt >= startDate && o.CreatedAt < endDate && o.Status == "completed")
                    .AsNoTracking()
                    .ToListAsync();

                var items = orders
                    .SelectMany(o => o.OrderItems)
                    .GroupBy(oi => new { oi.MenuItemId, oi.MenuItem.Name, oi.MenuItem.Category })
                    .Select(g => new ProductSalesSummary
                    {
                        MenuItemId = g.Key.MenuItemId,
                        ItemName = g.Key.Name ?? "Unknown",
                        Category = g.Key.Category ?? "Unknown",
                        QuantitySold = g.Sum(oi => oi.Quantity),
                        TotalSales = g.Sum(oi => oi.Subtotal)
                    })
                    .OrderByDescending(x => x.TotalSales)
                    .ToList();

                return items;
            }
        }
    }

    public class ProductSalesSummary
    {
        public int MenuItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
        public decimal TotalSales { get; set; }
    }
}
