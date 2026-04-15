namespace PharmacyAPI.DTOs
{

    public class LoyaltyPointResponseDto
    {
        public int Id { get; set; }
        public int Points { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int BalanceAfter { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }

    public class LoyaltySummaryDto
    {
        public int CurrentBalance { get; set; }
        public int TotalEarned { get; set; }
        public int TotalRedeemed { get; set; }
        public string Tier { get; set; } = string.Empty;
        public List<LoyaltyPointResponseDto> RecentTransactions { get; set; } = new();
    }

    public class AdminDashboardDto
    {
        public int TotalOrders { get; set; }
        public int PendingPrescriptions { get; set; }
        public int TotalMedicines { get; set; }
        public int TotalUsers { get; set; }
        public decimal TotalRevenue { get; set; }
        public int LowStockMedicines { get; set; }
        public List<RecentOrderDto> RecentOrders { get; set; } = new();
    }

    public class RecentOrderDto
    {
        public int OrderId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }


}
