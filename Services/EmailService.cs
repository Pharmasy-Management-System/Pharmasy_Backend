namespace PharmacyAPI.Services;

public class EmailService
{
    public Task SendVerificationEmail(string email, string token)
    {
        Console.WriteLine($"Verification mail sent to {email}: {token}");
        return Task.CompletedTask;
    }

    public Task SendPasswordReset(string email)
    {
        Console.WriteLine($"Password reset mail to {email}");
        return Task.CompletedTask;
    }

    public Task SendOrderCancellation(string email)
    {
        Console.WriteLine($"Order cancelled mail to {email}");
        return Task.CompletedTask;
    }
    public Task SendDeliveryReminder(string email)
    {
        Console.WriteLine($"Delivery reminder mail to {email}");
        return Task.CompletedTask;
    }
}