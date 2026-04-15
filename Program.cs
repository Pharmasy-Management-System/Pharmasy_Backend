using Microsoft.EntityFrameworkCore;

using PharmacyAPI.Repositories;
using PharmacyAPI.Services;

namespace PharmacyAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ✅ Add Controllers
            builder.Services.AddControllers();

            // ✅ OpenAPI / Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // ✅ CORS (IMPORTANT for Angular)
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy => policy
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
            });

            // ✅ DB Connection (MySQL)
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

            // ✅ Dependency Injection (VERY IMPORTANT)
            builder.Services.AddScoped<MedicineRepository>();
            builder.Services.AddScoped<MedicineService>();
            builder.Services.AddScoped<DiscountService>();

      
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowAll"); // Angular connection

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}