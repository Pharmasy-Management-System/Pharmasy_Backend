using PharmacyAPI.Data;
using PharmacyAPI.DTOs;
using PharmacyAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace PharmacyAPI.Services
{
    public interface IPrescriptionService
    {
        Task<PrescriptionResponseDto> UploadAsync(int userId, IFormFile file, UploadPrescriptionDto dto);
        Task<List<PrescriptionResponseDto>> GetUserPrescriptionsAsync(int userId);
        Task<List<PrescriptionResponseDto>> GetAllPrescriptionsAsync(string? status);
        Task<PrescriptionResponseDto> ReviewPrescriptionAsync(int id, int adminId, ReviewPrescriptionDto dto);
        Task<bool> DeleteAsync(int id, int userId);
    }

    public class PrescriptionService : IPrescriptionService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public PrescriptionService(AppDbContext db, IConfiguration config, IWebHostEnvironment env)
        {
            _db = db;
            _config = config;
            _env = env;
        }

        public async Task<PrescriptionResponseDto> UploadAsync(int userId, IFormFile file, UploadPrescriptionDto dto)
        {
            // Validate file
            var maxSize = (_config.GetValue<int>("FileStorage:MaxFileSizeMB")) * 1024 * 1024;
            if (file.Length > maxSize)
                throw new InvalidOperationException($"File size exceeds {_config["FileStorage:MaxFileSizeMB"]}MB limit.");

            var allowedExts = _config.GetSection("FileStorage:AllowedExtensions").Get<string[]>()!;
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExts.Contains(ext))
                throw new InvalidOperationException("File type not allowed. Use JPG, PNG, or PDF.");

            // Save file
            var uploadPath = Path.Combine(_env.WebRootPath ?? "wwwroot",
                _config["FileStorage:UploadPath"] ?? "Uploads/Prescriptions");
            Directory.CreateDirectory(uploadPath);

            var uniqueName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadPath, uniqueName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
                await file.CopyToAsync(stream);

            var prescription = new Prescription
            {
                UserId = userId,
                OrderId = dto.OrderId,
                FilePath = $"/Uploads/Prescriptions/{uniqueName}",
                OriginalFilename = file.FileName,
                FileSize = file.Length,
                MimeType = file.ContentType,
                DoctorName = dto.DoctorName,
                PatientName = dto.PatientName,
                IssuedDate = dto.IssuedDate != null ? DateOnly.Parse(dto.IssuedDate) : null,
                ExpiryDate = dto.ExpiryDate != null ? DateOnly.Parse(dto.ExpiryDate) : null,
                Status = PrescriptionStatus.Pending
            };

            _db.Prescriptions.Add(prescription);
            await _db.SaveChangesAsync();

            return await MapToDto(prescription);
        }

        public async Task<List<PrescriptionResponseDto>> GetUserPrescriptionsAsync(int userId)
        {
            var items = await _db.Prescriptions
                .Include(p => p.User)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.UploadedAt)
                .ToListAsync();
            return items.Select(MapToDto).Select(t => t.Result).ToList();
        }

        public async Task<List<PrescriptionResponseDto>> GetAllPrescriptionsAsync(string? status)
        {
            var query = _db.Prescriptions.Include(p => p.User).AsQueryable();
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<PrescriptionStatus>(status, true, out var s))
                query = query.Where(p => p.Status == s);
            var items = await query.OrderByDescending(p => p.UploadedAt).ToListAsync();
            return items.Select(MapToDto).Select(t => t.Result).ToList();
        }

        public async Task<PrescriptionResponseDto> ReviewPrescriptionAsync(int id, int adminId, ReviewPrescriptionDto dto)
        {
            var prescription = await _db.Prescriptions.FindAsync(id)
                ?? throw new KeyNotFoundException("Prescription not found.");

            if (!Enum.TryParse<PrescriptionStatus>(dto.Status, true, out var status))
                throw new InvalidOperationException("Invalid status. Use 'approved' or 'rejected'.");

            prescription.Status = status;
            prescription.AdminNotes = dto.AdminNotes;
            prescription.ReviewedBy = adminId;
            prescription.ReviewedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return await MapToDto(prescription);
        }

        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var prescription = await _db.Prescriptions.FindAsync(id);
            if (prescription == null || prescription.UserId != userId) return false;
            if (prescription.Status != PrescriptionStatus.Pending)
                throw new InvalidOperationException("Cannot delete a reviewed prescription.");
            _db.Prescriptions.Remove(prescription);
            await _db.SaveChangesAsync();
            return true;
        }

        private async Task<PrescriptionResponseDto> MapToDto(Prescription p)
        {
            var user = p.User ?? await _db.Users.FindAsync(p.UserId);
            return new PrescriptionResponseDto
            {
                Id = p.Id,
                UserId = p.UserId,
                UserName = user?.FullName ?? "Unknown",
                OriginalFilename = p.OriginalFilename,
                DoctorName = p.DoctorName,
                PatientName = p.PatientName,
                IssuedDate = p.IssuedDate?.ToString("yyyy-MM-dd"),
                ExpiryDate = p.ExpiryDate?.ToString("yyyy-MM-dd"),
                Status = p.Status.ToString(),
                AdminNotes = p.AdminNotes,
                UploadedAt = p.UploadedAt,
                ReviewedAt = p.ReviewedAt
            };
        }
    }

}
