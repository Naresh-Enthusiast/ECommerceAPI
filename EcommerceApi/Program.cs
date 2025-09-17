namespace EcommerceApi;
using EcommerceApi.Data;
using EcommerceApi.Services.Implementations;
using EcommerceApi.Services.Interfaces;
using EcommerceApi.Repositories.Interfaces;
using EcommerceApi.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers();

        builder.Services.AddDbContext<EcommerceDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        // Register Repository
        builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

        // Register Service
        builder.Services.AddScoped<ICategoryService, CategoryService>();

        // Swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();

        app.MapControllers();
        app.Run();
    }
}
