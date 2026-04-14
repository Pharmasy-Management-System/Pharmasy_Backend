namespace PharmacyAPI.Models;

public class LoginHistory
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime LoginTime { get; set; } = DateTime.UtcNow;
    public string IpAddress { get; set; } = string.Empty;
}