using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyAPI.Models
{
    [Table("loyalty_points")]
    public class LoyaltyPoint
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        public int? OrderId { get; set; }

        [Required]
        public int Points { get; set; }

        [Required]
        public TransactionType TransactionType { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }

        public int BalanceAfter { get; set; } = 0;

        public DateTime? ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }

    [Table("loyalty_summary")]
    public class LoyaltySummary
    {
        [Key]
        public int UserId { get; set; }
        public int TotalPointsEarned { get; set; } = 0;
        public int TotalPointsRedeemed { get; set; } = 0;
        public int CurrentBalance { get; set; } = 0;
        public LoyaltyTier Tier { get; set; } = LoyaltyTier.Bronze;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }

    public enum TransactionType { Earned, Redeemed, Expired, Bonus, Adjustment }
    public enum LoyaltyTier { Bronze, Silver, Gold, Platinum }

}
