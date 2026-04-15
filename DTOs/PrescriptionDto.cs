namespace PharmacyAPI.DTOs
{
    public class UploadPrescriptionDto
    {
        public int? OrderId { get; set; }
        public string? DoctorName { get; set; }
        public string? PatientName { get; set; }
        public string? IssuedDate { get; set; }
        public string? ExpiryDate { get; set; }
    }

    public class PrescriptionResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string OriginalFilename { get; set; } = string.Empty;
        public string? DoctorName { get; set; }
        public string? PatientName { get; set; }
        public string? IssuedDate { get; set; }
        public string? ExpiryDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? AdminNotes { get; set; }
        public DateTime UploadedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }

    public class ReviewPrescriptionDto
    {
        public string Status { get; set; } = string.Empty; // approved / rejected
        public string? AdminNotes { get; set; }
    }

}
