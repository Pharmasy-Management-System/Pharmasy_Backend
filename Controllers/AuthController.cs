using Microsoft.AspNetCore.Mvc;
using PharmacyAPI.DTOs;
using PharmacyAPI.Services;
using PharmacyAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace PharmacyAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _service;
    private readonly AppDbContext _context;

    public AuthController(AuthService service, AppDbContext context)
    {
        _service = service;
        _context = context;
    }
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
       => Ok(await _service.Register(dto));

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return Ok(await _service.Login(dto, ip));
    }

    [HttpGet("verify-email")]
    public async Task<IActionResult> VerifyEmail(string token)
    {
        var record = await _context.EmailVerifications
            .FirstOrDefaultAsync(x => x.Token == token && !x.IsUsed);

        if (record == null || record.ExpiryDate < DateTime.UtcNow)
            return BadRequest("Invalid token");
        var user = await _context.Users.FirstAsync(x => x.Email == record.Email);
        user.IsEmailVerified = true;
        record.IsUsed = true;

        await _context.SaveChangesAsync();
        return Ok("Email verified successfully");
    }
}