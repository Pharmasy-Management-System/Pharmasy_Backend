using PharmacyAPI.DTOs;
using PharmacyAPI.Helpers;
using PharmacyAPI.Models;
using PharmacyAPI.Repositories;
using PharmacyAPI.Data;

namespace PharmacyAPI.Services;

public class AuthService
{
    private readonly UserRepository _repo;
    private readonly JwtHelper _jwt;
    private readonly EmailService _email;
    private readonly AppDbContext _context;

    public AuthService(UserRepository repo, JwtHelper jwt, EmailService email, AppDbContext context)
    {
        _repo = repo;
        _jwt = jwt;
        _email = email;
        _context = context;
    }

    public async Task<string> Register(RegisterDto dto)
    {
        var existing = await _repo.GetByEmailAsync(dto.Email);
        if (existing != null) throw new Exception("Email already exists");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = PasswordHasher.Hash(dto.Password)
        };

        await _repo.AddAsync(user);

        var token = Guid.NewGuid().ToString();
        _context.EmailVerifications.Add(new EmailVerification
        {
            Email = dto.Email,
            Token = token,
            ExpiryDate = DateTime.UtcNow.AddHours(24)
        });
        await _context.SaveChangesAsync();

        await _email.SendVerificationEmail(dto.Email, token);
        return "Registration successful. Verify email before login.";
    }

    public async Task<string> Login(LoginDto dto, string ip)
    {
        var user = await _repo.GetByEmailAsync(dto.Email);
        if (user == null) throw new Exception("User not found");

        if (!user.IsEmailVerified)
            throw new Exception("Verify email first");

        if (!PasswordHasher.Verify(dto.Password, user.PasswordHash))
            throw new Exception("Invalid password");
        user.LastLogin = DateTime.UtcNow;
        await _repo.UpdateAsync(user);

        _context.LoginHistories.Add(new LoginHistory
        {
            UserId = user.Id,
            IpAddress = ip
        });
        await _context.SaveChangesAsync();

        return _jwt.GenerateToken(user.Email);
    }
}