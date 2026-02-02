using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JollibeeERP.Models;

namespace JollibeeERP.Services
{
    public class OrderService
    {
        private readonly DatabaseContext _context;
        private readonly InventoryService _inventoryService;

        public OrderService(DatabaseContext context, InventoryService inventoryService)
        {
            _context = context;
            _inventoryService = inventoryService;
        }

        public async Task<(bool Success, string Message, Order? Order)> CreateOrderAsync(
            List<(MenuItem Item, int Quantity)> items,
            string customerName,
            string orderType,
            string paymentMethod,
            int? createdBy = null)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Check ingredient availability for all items
                foreach (var (item, quantity) in items)
                {
                    if (item.RecipeId.HasValue)
                    {
                        var available = await _inventoryService.CheckIngredientAvailabilityAsync(item.RecipeId.Value, quantity);
                        if (!available)
                        {
                            return (false, $"Insufficient ingredients for {item.Name}.", null);
                        }
                    }
                }

                // Calculate totals
                decimal subtotal = items.Sum(x => x.Item.Price * x.Quantity);
                decimal tax = subtotal * 0.12m; // 12% VAT
                decimal total = subtotal + tax;

                // Generate order number
                string orderNumber = $"ORD-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";

                // Create order
                var order = new Order
                {
                    OrderNumber = orderNumber,
                    CustomerName = customerName,
                    OrderType = orderType,
                    Subtotal = subtotal,
                    Tax = tax,
                    Total = total,
                    PaymentMethod = paymentMethod,
                    Status = "pending",
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.Now
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Create order items and deduct ingredients
                foreach (var (item, quantity) in items)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.OrderId,
                        MenuItemId = item.MenuItemId,
                        Quantity = quantity,
                        UnitPrice = item.Price,
                        Subtotal = item.Price * quantity
                    };

                    _context.OrderItems.Add(orderItem);

                    // Deduct ingredients if recipe exists
                    if (item.RecipeId.HasValue)
                    {
                        await _inventoryService.DeductIngredientsForRecipeAsync(
                            item.RecipeId.Value,
                            quantity,
                            order.OrderId,
                            createdBy);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, "Order created successfully.", order);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Error creating order: {ex.Message}", null);
            }
        }

        public async Task<List<Order>> GetOrdersAsync(DateTime? startDate = null, DateTime? endDate = null, string? status = null)
        {
            var query = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .AsSplitQuery()
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(o => o.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(o => o.CreatedAt <= endDate.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(o => o.Status == status);

            return await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .AsSplitQuery()
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        public async Task<Order?> GetOrderByNumberAsync(string orderNumber)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .AsSplitQuery()
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            try
            {
                var order = await _context.Orders.FindAsync(orderId);
                if (order == null) return false;

                order.Status = status;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Dictionary<string, decimal>> GetSalesStatisticsAsync(DateTime startDate, DateTime endDate)
        {
            var orders = await _context.Orders
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate && o.Status == "completed")
                .ToListAsync();

            return new Dictionary<string, decimal>
            {
                ["TotalSales"] = orders.Sum(o => o.Total),
                ["TotalOrders"] = orders.Count,
                ["AverageOrderValue"] = orders.Any() ? orders.Average(o => o.Total) : 0,
                ["TotalTax"] = orders.Sum(o => o.Tax)
            };
        }
    }
}
