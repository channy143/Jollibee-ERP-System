using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JollibeeERP.Models;

namespace JollibeeERP.Services
{
    public class CustomerService
    {
        private readonly DatabaseContext _context;

        public CustomerService(DatabaseContext context)
        {
            _context = context;
        }

        // CUSTOMER FEEDBACK
        public async Task<List<CustomerFeedback>> GetAllFeedbackAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.CustomerFeedbacks.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(f => f.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(f => f.CreatedAt <= endDate.Value);

            return await query.OrderByDescending(f => f.CreatedAt).ToListAsync();
        }

        public async Task<(bool Success, string Message)> AddFeedbackAsync(CustomerFeedback feedback)
        {
            try
            {
                feedback.CreatedAt = DateTime.Now;
                _context.CustomerFeedbacks.Add(feedback);
                await _context.SaveChangesAsync();

                return (true, "Feedback submitted successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<Dictionary<string, object>> GetFeedbackAnalyticsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var feedbacks = await GetAllFeedbackAsync(startDate, endDate);

            var avgRating = feedbacks.Any() ? feedbacks.Average(f => f.Rating) : 0;
            var totalFeedback = feedbacks.Count;

            var ratingDistribution = feedbacks
                .GroupBy(f => f.Rating)
                .Select(g => new
                {
                    Rating = g.Key,
                    Count = g.Count(),
                    Percentage = (decimal)g.Count() / totalFeedback * 100
                })
                .OrderByDescending(x => x.Rating)
                .ToList();

            var categoryBreakdown = feedbacks
                .Where(f => !string.IsNullOrEmpty(f.Category))
                .GroupBy(f => f.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Count = g.Count(),
                    AvgRating = g.Average(f => f.Rating)
                })
                .OrderByDescending(x => x.Count)
                .ToList();

            return new Dictionary<string, object>
            {
                ["AverageRating"] = avgRating,
                ["TotalFeedback"] = totalFeedback,
                ["RatingDistribution"] = ratingDistribution,
                ["CategoryBreakdown"] = categoryBreakdown
            };
        }

        // LOYALTY PROGRAM
        public async Task<List<LoyaltyMember>> GetAllLoyaltyMembersAsync()
        {
            return await _context.LoyaltyMembers
                .OrderByDescending(m => m.Points)
                .ToListAsync();
        }

        public async Task<LoyaltyMember?> GetLoyaltyMemberByCodeAsync(string memberCode)
        {
            return await _context.LoyaltyMembers
                .FirstOrDefaultAsync(m => m.MemberCode == memberCode);
        }

        public async Task<(bool Success, string Message, LoyaltyMember? Member)> RegisterLoyaltyMemberAsync(LoyaltyMember member)
        {
            try
            {
                var exists = await _context.LoyaltyMembers.AnyAsync(m => m.MemberCode == member.MemberCode);
                if (exists)
                    return (false, "Member code already exists.", null);

                member.JoinDate = DateTime.Now;
                member.Points = 0;
                member.Tier = "bronze";
                member.Status = "active";

                _context.LoyaltyMembers.Add(member);
                await _context.SaveChangesAsync();

                return (true, "Member registered successfully.", member);
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}", null);
            }
        }

        public async Task<(bool Success, string Message)> AddPointsAsync(int memberId, int points, string reason)
        {
            try
            {
                var member = await _context.LoyaltyMembers.FindAsync(memberId);
                if (member == null)
                    return (false, "Member not found.");

                member.Points += points;
                member.LifetimePoints += points;

                // Update tier based on lifetime points
                if (member.LifetimePoints >= 10000)
                    member.Tier = "platinum";
                else if (member.LifetimePoints >= 5000)
                    member.Tier = "gold";
                else if (member.LifetimePoints >= 1000)
                    member.Tier = "silver";
                else
                    member.Tier = "bronze";

                await _context.SaveChangesAsync();

                return (true, $"{points} points added successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> RedeemPointsAsync(int memberId, int points)
        {
            try
            {
                var member = await _context.LoyaltyMembers.FindAsync(memberId);
                if (member == null)
                    return (false, "Member not found.");

                if (member.Points < points)
                    return (false, "Insufficient points.");

                member.Points -= points;
                await _context.SaveChangesAsync();

                return (true, $"{points} points redeemed successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        // PROMOTIONS
        public async Task<List<Promotion>> GetActivePromotionsAsync()
        {
            var now = DateTime.Now;
            return await _context.Promotions
                .Where(p => p.Status == "active" && p.StartDate <= now && p.EndDate >= now)
                .OrderBy(p => p.StartDate)
                .ToListAsync();
        }

        public async Task<(bool Success, string Message)> CreatePromotionAsync(Promotion promotion)
        {
            try
            {
                var exists = await _context.Promotions.AnyAsync(p => p.PromotionCode == promotion.PromotionCode);
                if (exists)
                    return (false, "Promotion code already exists.");

                promotion.CreatedAt = DateTime.Now;
                promotion.UpdatedAt = DateTime.Now;
                promotion.UsageCount = 0;

                _context.Promotions.Add(promotion);
                await _context.SaveChangesAsync();

                return (true, "Promotion created successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message, decimal Discount)> ApplyPromotionAsync(string promotionCode, decimal orderTotal)
        {
            try
            {
                var now = DateTime.Now;
                var promotion = await _context.Promotions
                    .FirstOrDefaultAsync(p => p.PromotionCode == promotionCode &&
                                             p.Status == "active" &&
                                             p.StartDate <= now &&
                                             p.EndDate >= now);

                if (promotion == null)
                    return (false, "Invalid or expired promotion code.", 0);

                if (promotion.MinPurchase.HasValue && orderTotal < promotion.MinPurchase.Value)
                    return (false, $"Minimum purchase of ₱{promotion.MinPurchase.Value:N2} required.", 0);

                if (promotion.UsageLimit.HasValue && promotion.UsageCount >= promotion.UsageLimit.Value)
                    return (false, "Promotion usage limit reached.", 0);

                decimal discount = 0;
                if (promotion.DiscountType == "percentage")
                {
                    discount = orderTotal * (promotion.DiscountValue / 100);
                    if (promotion.MaxDiscount.HasValue && discount > promotion.MaxDiscount.Value)
                        discount = promotion.MaxDiscount.Value;
                }
                else // fixed_amount
                {
                    discount = promotion.DiscountValue;
                }

                promotion.UsageCount++;
                await _context.SaveChangesAsync();

                return (true, "Promotion applied successfully.", discount);
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}", 0);
            }
        }
    }
}
