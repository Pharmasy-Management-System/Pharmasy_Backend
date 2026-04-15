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
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _service;
        public ReviewController(IReviewService service) => _service = service;

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateReviewDto dto)
        {
            if (dto.Rating < 1 || dto.Rating > 5)
                return BadRequest(new { message = "Rating must be between 1 and 5." });
            try
            {
                var result = await _service.CreateAsync(GetUserId(), dto);
                return Ok(new { success = true, data = result, message = "Review submitted." });
            }
            catch (InvalidOperationException ex)
            { return BadRequest(new { success = false, message = ex.Message }); }
            catch (KeyNotFoundException ex)
            { return NotFound(new { success = false, message = ex.Message }); }
        }

        [HttpGet("medicine/{medicineId}")]
        public async Task<IActionResult> GetForMedicine(int medicineId)
        {
            var result = await _service.GetMedicineRatingsAsync(medicineId);
            return Ok(new { success = true, data = result });
        }

        [HttpGet("my")]
        [Authorize]
        public async Task<IActionResult> GetMine()
        {
            var result = await _service.GetUserReviewsAsync(GetUserId());
            return Ok(new { success = true, data = result });
        }

        [HttpPost("{id}/helpful")]
        [Authorize]
        public async Task<IActionResult> MarkHelpful(int id)
        {
            var success = await _service.MarkHelpfulAsync(id);
            if (!success) return NotFound(new { message = "Review not found." });
            return Ok(new { success = true, message = "Marked as helpful." });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                bool isAdmin = User.IsInRole("admin");
                var deleted = await _service.DeleteAsync(id, GetUserId(), isAdmin);
                if (!deleted) return NotFound();
                return Ok(new { success = true });
            }
            catch (UnauthorizedAccessException ex)
            { return Forbid(); }
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

}
