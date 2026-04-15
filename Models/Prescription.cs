using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyAPI.Models
{
    [Table("prescriptions")]
    public class Prescription
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        public int? OrderId { get; set; }

        [Required, MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string OriginalFilename { get; set; } = string.Empty;

        public long? FileSize { get; set; }

        [MaxLength(100)]
        public string? MimeType { get; set; }

        [MaxLength(255)]
        public string? DoctorName { get; set; }

        [MaxLength(255)]
        public string? PatientName { get; set; }

        public DateOnly? IssuedDate { get; set; }
        public DateOnly? ExpiryDate { get; set; }

        public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Pending;

        public string? AdminNotes { get; set; }

        public int? ReviewedBy { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("ReviewedBy")]
        public virtual User? Reviewer { get; set; }
    }

    public enum PrescriptionStatus
    {
        Pending, Approved, Rejected, Expired
    }
}