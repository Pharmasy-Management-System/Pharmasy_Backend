using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Models;


namespace PharmacyAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<EmailVerification> EmailVerifications => Set<EmailVerification>();
    public DbSet<LoginHistory> LoginHistories => Set<LoginHistory>();
}
namespace PharmacyAPI.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<LoyaltyPoint> LoyaltyPoints { get; set; }
        public DbSet<LoyaltySummary> LoyaltySummaries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique constraint: one review per user per medicine
            modelBuilder.Entity<Review>()
                .HasIndex(r => new { r.UserId, r.MedicineId })
                .IsUnique();

            // Enum conversions
            modelBuilder.Entity<Prescription>()
                .Property(p => p.Status)
                .HasConversion<string>();

            modelBuilder.Entity<LoyaltyPoint>()
                .Property(l => l.TransactionType)
                .HasConversion<string>();

            modelBuilder.Entity<LoyaltySummary>()
                .Property(l => l.Tier)
                .HasConversion<string>();

            modelBuilder.Entity<Order>()
                .Property(o => o.Status)
                .HasConversion<string>();
        }

    }
}

