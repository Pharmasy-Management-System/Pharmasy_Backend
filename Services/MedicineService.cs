public class MedicineService
{
    private readonly MedicineRepository _repo;

    public MedicineService(MedicineRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<MedicineDto>> GetAll(int page, int pageSize)
    {
        var medicines = await _repo.GetAll(page, pageSize);

        return medicines.Select(m => new MedicineDto
        {
            Id = m.Id,
            Name = m.Name,
            Price = m.Price,
            ImageUrl = m.ImageUrl,
            Stock = m.Stock,
            CategoryName = m.Category.Name
        }).ToList();
    }
}