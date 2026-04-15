using PharmacyAPI.Data;
using PharmacyAPI.DTOs;
using PharmacyAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace PharmacyAPI.Services
{
    public interface IReviewService
    {
        Task<ReviewResponseDto> CreateAsync(int userId, CreateReviewDto dto);
        Task<MedicineRatingSummaryDto> GetMedicineRatingsAsync(int medicineId);
        Task<List<ReviewResponseDto>> GetUserReviewsAsync(int userId);
        Task<bool> MarkHelpfulAsync(int reviewId);
        Task<bool> DeleteAsync(int reviewId, int userId, bool isAdmin);
    }

    public class ReviewService : IReviewService
    {
        private readonly AppDbContext _db;

        public ReviewService(AppDbContext db) => _db = db;

        public async Task<ReviewResponseDto> CreateAsync(int userId, CreateReviewDto dto)
        {
            var exists = await _db.Reviews.AnyAsync(r => r.UserId == userId && r.MedicineId == dto.MedicineId);
            if (exists) throw new InvalidOperationException("You have already reviewed this medicine.");

            var medicine = await _db.Medicines.FindAsync(dto.MedicineId)
                ?? throw new KeyNotFoundException("Medicine not found.");

            bool isVerified = dto.OrderId.HasValue && await _db.OrderItems
                .AnyAsync(oi => oi.MedicineId == dto.MedicineId && oi.Order.UserId == userId
                             && oi.Order.Status == OrderStatus.Delivered);

            var review = new Review
            {
                UserId = userId,
                MedicineId = dto.MedicineId,
                OrderId = dto.OrderId,
                Rating = dto.Rating,
                Title = dto.Title,
                Comment = dto.Comment,
                IsVerifiedPurchase = isVerified
            };

            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();
            await UpdateMedicineRatingAsync(dto.MedicineId);

            return await MapToDto(review);
        }

        public async Task<MedicineRatingSummaryDto> GetMedicineRatingsAsync(int medicineId)
        {
            var reviews = await _db.Reviews
                .Include(r => r.User)
                .Where(r => r.MedicineId == medicineId && r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var dist = Enumerable.Range(1, 5)
                .ToDictionary(i => i, i => reviews.Count(r => r.Rating == i));

            return new MedicineRatingSummaryDto
            {
                MedicineId = medicineId,
                AverageRating = reviews.Count > 0 ? Math.Round((decimal)reviews.Average(r => r.Rating), 2) : 0,
                TotalReviews = reviews.Count,
                RatingDistribution = dist,
                RecentReviews = reviews.Take(10).Select(r => MapToDto(r).Result).ToList()
            };
        }

        public async Task<List<ReviewResponseDto>> GetUserReviewsAsync(int userId)
        {
            var reviews = await _db.Reviews
                .Include(r => r.Medicine)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return reviews.Select(r => MapToDto(r).Result).ToList();
        }

        public async Task<bool> MarkHelpfulAsync(int reviewId)
        {
            var review = await _db.Reviews.FindAsync(reviewId);
            if (review == null) return false;
            review.HelpfulCount++;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int reviewId, int userId, bool isAdmin)
        {
            var review = await _db.Reviews.FindAsync(reviewId);
            if (review == null) return false;
            if (!isAdmin && review.UserId != userId)
                throw new UnauthorizedAccessException("You can only delete your own reviews.");
            _db.Reviews.Remove(review);
            await _db.SaveChangesAsync();
            await UpdateMedicineRatingAsync(review.MedicineId);
            return true;
        }

        private async Task UpdateMedicineRatingAsync(int medicineId)
        {
            var reviews = await _db.Reviews
                .Where(r => r.MedicineId == medicineId && r.IsApproved).ToListAsync();
            var medicine = await _db.Medicines.FindAsync(medicineId);
            if (medicine == null) return;
            medicine.AverageRating = reviews.Count > 0
                ? Math.Round((decimal)reviews.Average(r => r.Rating), 2) : 0;
            medicine.ReviewCount = reviews.Count;
            await _db.SaveChangesAsync();
        }

        private async Task<ReviewResponseDto> MapToDto(Review r)
        {
            var user = r.User ?? await _db.Users.FindAsync(r.UserId);
            var med = r.Medicine ?? await _db.Medicines.FindAsync(r.MedicineId);
            return new ReviewResponseDto
            {
                Id = r.Id,
                UserId = r.UserId,
                UserName = user?.FullName ?? "Unknown",
                MedicineId = r.MedicineId,
                MedicineName = med?.Name ?? "Unknown",
                Rating = r.Rating,
                Title = r.Title,
                Comment = r.Comment,
                IsVerifiedPurchase = r.IsVerifiedPurchase,
                HelpfulCount = r.HelpfulCount,
                CreatedAt = r.CreatedAt
            };
        }
    }

}
