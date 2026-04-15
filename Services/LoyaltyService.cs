using PharmacyAPI.DTOs;
using PharmacyAPI.Models;
using PharmacyAPI.Data;
using Microsoft.EntityFrameworkCore;
namespace PharmacyAPI.Services
{
    public interface ILoyaltyService
    {
        Task<LoyaltySummaryDto> GetSummaryAsync(int userId);
        Task EarnPointsAsync(int userId, int orderId, decimal orderAmount);
        Task<bool> RedeemPointsAsync(int userId, int points, int orderId);
    }

    public class LoyaltyService : ILoyaltyService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public LoyaltyService(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<LoyaltySummaryDto> GetSummaryAsync(int userId)
        {
            var summary = await _db.LoyaltySummaries.FindAsync(userId);
            var transactions = await _db.LoyaltyPoints
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.CreatedAt)
                .Take(20).ToListAsync();

            return new LoyaltySummaryDto
            {
                CurrentBalance = summary?.CurrentBalance ?? 0,
                TotalEarned = summary?.TotalPointsEarned ?? 0,
                TotalRedeemed = summary?.TotalPointsRedeemed ?? 0,
                Tier = summary?.Tier.ToString() ?? "Bronze",
                RecentTransactions = transactions.Select(t => new LoyaltyPointResponseDto
                {
                    Id = t.Id,
                    Points = t.Points,
                    TransactionType = t.TransactionType.ToString(),
                    Description = t.Description,
                    BalanceAfter = t.BalanceAfter,
                    CreatedAt = t.CreatedAt,
                    ExpiresAt = t.ExpiresAt
                }).ToList()
            };
        }

        public async Task EarnPointsAsync(int userId, int orderId, decimal orderAmount)
        {
            int pointsPerDollar = _config.GetValue<int>("LoyaltySettings:PointsPerDollar", 10);
            int pointsEarned = (int)(orderAmount * pointsPerDollar);

            var summary = await GetOrCreateSummaryAsync(userId);
            summary.TotalPointsEarned += pointsEarned;
            summary.CurrentBalance += pointsEarned;
            summary.Tier = CalculateTier(summary.TotalPointsEarned);
            summary.LastUpdated = DateTime.UtcNow;

            var expiryDays = _config.GetValue<int>("LoyaltySettings:ExpiryDays", 365);
            _db.LoyaltyPoints.Add(new LoyaltyPoint
            {
                UserId = userId,
                OrderId = orderId,
                Points = pointsEarned,
                TransactionType = TransactionType.Earned,
                Description = $"Points earned for order #{orderId}",
                BalanceAfter = summary.CurrentBalance,
                ExpiresAt = DateTime.UtcNow.AddDays(expiryDays)
            });

            await _db.SaveChangesAsync();
        }

        public async Task<bool> RedeemPointsAsync(int userId, int points, int orderId)
        {
            var summary = await _db.LoyaltySummaries.FindAsync(userId);
            if (summary == null || summary.CurrentBalance < points) return false;

            summary.TotalPointsRedeemed += points;
            summary.CurrentBalance -= points;
            summary.LastUpdated = DateTime.UtcNow;

            _db.LoyaltyPoints.Add(new LoyaltyPoint
            {
                UserId = userId,
                OrderId = orderId,
                Points = -points,
                TransactionType = TransactionType.Redeemed,
                Description = $"Points redeemed for order #{orderId}",
                BalanceAfter = summary.CurrentBalance
            });

            await _db.SaveChangesAsync();
            return true;
        }

        private async Task<LoyaltySummary> GetOrCreateSummaryAsync(int userId)
        {
            var summary = await _db.LoyaltySummaries.FindAsync(userId);
            if (summary != null) return summary;
            summary = new LoyaltySummary { UserId = userId };
            _db.LoyaltySummaries.Add(summary);
            return summary;
        }

        private static LoyaltyTier CalculateTier(int totalPoints) => totalPoints switch
        {
            >= 10000 => LoyaltyTier.Platinum,
            >= 5000 => LoyaltyTier.Gold,
            >= 1000 => LoyaltyTier.Silver,
            _ => LoyaltyTier.Bronze
        };
    }

}
