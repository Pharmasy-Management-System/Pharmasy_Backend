using Microsoft.EntityFrameworkCore;

public class MedicineRepository
{
    private readonly AppDbContext _context;

    public MedicineRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Medicine>> GetAll(int page, int pageSize)
    {
        return await _context.Medicines
            .Include(m => m.Category)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<List<Medicine>> Search(string name)
    {
        return await _context.Medicines
            .Where(m => m.Name.Contains(name))
            .ToListAsync();
    }
}