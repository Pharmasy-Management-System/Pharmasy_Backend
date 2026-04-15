using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmacyAPI.DTOs;
using PharmacyAPI.Services;
using System.Security.Claims;

namespace PharmacyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PrescriptionController : ControllerBase
    {
        private readonly IPrescriptionService _service;

        public PrescriptionController(IPrescriptionService service) => _service = service;

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] UploadPrescriptionDto dto)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No file provided." });
            try
            {
                int userId = GetUserId();
                var result = await _service.UploadAsync(userId, file, dto);
                return Ok(new { success = true, data = result, message = "Prescription uploaded successfully." });
            }
            catch (InvalidOperationException ex)
            { return BadRequest(new { success = false, message = ex.Message }); }
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMine()
        {
            var result = await _service.GetUserPrescriptionsAsync(GetUserId());
            return Ok(new { success = true, data = result });
        }

        [HttpGet]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetAll([FromQuery] string? status)
        {
            var result = await _service.GetAllPrescriptionsAsync(status);
            return Ok(new { success = true, data = result, total = result.Count });
        }

        [HttpPut("{id}/review")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Review(int id, [FromBody] ReviewPrescriptionDto dto)
        {
            try
            {
                int adminId = GetUserId();
                var result = await _service.ReviewPrescriptionAsync(id, adminId, dto);
                return Ok(new { success = true, data = result, message = $"Prescription {dto.Status}." });
            }
            catch (KeyNotFoundException ex)
            { return NotFound(new { success = false, message = ex.Message }); }
            catch (InvalidOperationException ex)
            { return BadRequest(new { success = false, message = ex.Message }); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id, GetUserId());
                if (!deleted) return NotFound(new { success = false, message = "Prescription not found." });
                return Ok(new { success = true, message = "Prescription deleted." });
            }
            catch (InvalidOperationException ex)
            { return BadRequest(new { success = false, message = ex.Message }); }
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

}
