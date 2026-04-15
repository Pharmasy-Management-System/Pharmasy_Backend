using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmacyAPI.Services;
using System.Security.Claims;

namespace PharmacyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LoyaltyController : ControllerBase
    {
        private readonly ILoyaltyService _service;
        public LoyaltyController(ILoyaltyService service) => _service = service;

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var result = await _service.GetSummaryAsync(GetUserId());
            return Ok(new { success = true, data = result });
        }

        [HttpPost("redeem")]
        public async Task<IActionResult> Redeem([FromBody] RedeemPointsRequest req)
        {
            if (req.Points <= 0)
                return BadRequest(new { message = "Points must be greater than 0." });
            var success = await _service.RedeemPointsAsync(GetUserId(), req.Points, req.OrderId);
            if (!success)
                return BadRequest(new { message = "Insufficient points or invalid request." });
            return Ok(new { success = true, message = $"{req.Points} points redeemed successfully." });
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    public class RedeemPointsRequest
    {
        public int Points { get; set; }
        public int OrderId { get; set; }
    }

}
