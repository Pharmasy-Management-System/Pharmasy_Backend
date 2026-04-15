using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.DTOs;
using PharmacyAPI.Models;
namespace PharmacyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db) => _db = db;

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var dashboard = new AdminDashboardDto
            {
                TotalOrders = await _db.Orders.CountAsync(),
                PendingPrescriptions = await _db.Prescriptions
                    .CountAsync(p => p.Status == PrescriptionStatus.Pending),
                TotalMedicines = await _db.Medicines.CountAsync(m => m.IsActive),
                TotalUsers = await _db.Users.CountAsync(u => u.Role == "customer"),
                TotalRevenue = await _db.Orders
                    .Where(o => o.Status == OrderStatus.Delivered)
                    .SumAsync(o => (decimal?)o.TotalAmount) ?? 0,
                LowStockMedicines = await _db.Medicines.CountAsync(m => m.StockQuantity < 10 && m.IsActive),
                RecentOrders = await _db.Orders
                    .Include(o => o.User)
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(10)
                    .Select(o => new RecentOrderDto
                    {
                        OrderId = o.Id,
                        UserName = o.User.FullName,
                        Amount = o.TotalAmount,
                        Status = o.Status.ToString(),
                        CreatedAt = o.CreatedAt
                    }).ToListAsync()
            };
            return Ok(new { success = true, data = dashboard });
        }

        // Medicines CRUD
        [HttpGet("medicines")]
        public async Task<IActionResult> GetMedicines([FromQuery] string? search, [FromQuery] string? category)
        {
            var query = _db.Medicines.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(m => m.Name.Contains(search) || m.Description!.Contains(search));
            if (!string.IsNullOrEmpty(category))
                query = query.Where(m => m.Category == category);
            var medicines = await query.OrderBy(m => m.Name).ToListAsync();
            return Ok(new { success = true, data = medicines });
        }

        [HttpPost("medicines")]
        public async Task<IActionResult> CreateMedicine([FromBody] Medicine medicine)
        {
            medicine.CreatedAt = DateTime.UtcNow;
            medicine.UpdatedAt = DateTime.UtcNow;
            _db.Medicines.Add(medicine);
            await _db.SaveChangesAsync();
            return Ok(new { success = true, data = medicine, message = "Medicine created." });
        }

        [HttpPut("medicines/{id}")]
        public async Task<IActionResult> UpdateMedicine(int id, [FromBody] Medicine updated)
        {
            var medicine = await _db.Medicines.FindAsync(id);
            if (medicine == null) return NotFound(new { message = "Medicine not found." });
            medicine.Name = updated.Name;
            medicine.Description = updated.Description;
            medicine.Price = updated.Price;
            medicine.StockQuantity = updated.StockQuantity;
            medicine.Category = updated.Category;
            medicine.RequiresPrescription = updated.RequiresPrescription;
            medicine.IsActive = updated.IsActive;
            medicine.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(new { success = true, data = medicine });
        }

        [HttpDelete("medicines/{id}")]
        public async Task<IActionResult> DeleteMedicine(int id)
        {
            var medicine = await _db.Medicines.FindAsync(id);
            if (medicine == null) return NotFound();
            medicine.IsActive = false; // Soft delete
            await _db.SaveChangesAsync();
            return Ok(new { success = true, message = "Medicine deactivated." });
        }

        // Orders management
        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders([FromQuery] string? status)
        {
            var query = _db.Orders.Include(o => o.User).AsQueryable();
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, true, out var s))
                query = query.Where(o => o.Status == s);
            var orders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
            return Ok(new { success = true, data = orders });
        }

        [HttpPut("orders/{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null) return NotFound();
            if (Enum.TryParse<OrderStatus>(dto.Status, true, out var status))
                order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(new { success = true, data = order });
        }

        // User management
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _db.Users
                .Where(u => u.Role == "customer")
                .Select(u => new { u.Id, u.FullName, u.Email, u.Phone, u.IsActive, u.CreatedAt })
                .ToListAsync();
            return Ok(new { success = true, data = users });
        }
    }

    public class UpdateOrderStatusDto { public string Status { get; set; } = string.Empty; }

}
