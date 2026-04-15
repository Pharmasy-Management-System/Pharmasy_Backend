using Microsoft.EntityFrameworkCore;

public class DiscountService
{
    private readonly AppDbContext _context;

    public DiscountService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Discount> ApplyCoupon(string code)
    {
        return await _context.Discounts
            .FirstOrDefaultAsync(d => d.Code == code && d.ExpiryDate > DateTime.Now);
    }
}