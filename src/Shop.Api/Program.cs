using Microsoft.EntityFrameworkCore;
using Shop.Api.Data;
using Shop.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var provider = builder.Configuration["DatabaseProvider"]?.ToLowerInvariant()
               ?? Environment.GetEnvironmentVariable("DB_PROVIDER")?.ToLowerInvariant()
               ?? "sqlserver";

var sqlServerConnection = builder.Configuration.GetConnectionString("SqlServer")
    ?? "Server=localhost,1433;Database=ShopDb;User Id=sa;Password=Your_strong_password123;TrustServerCertificate=true";
var postgresConnection = builder.Configuration.GetConnectionString("Postgres")
    ?? "Host=localhost;Port=5432;Database=shopdb;Username=postgres;Password=postgres";

builder.Services.AddDbContext<ShopDbContext>(options =>
{
    _ = provider switch
    {
        "postgres" or "postgresql" => options.UseNpgsql(postgresConnection),
        _ => options.UseSqlServer(sqlServerConnection)
    };
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShopDbContext>();
    db.Database.EnsureCreated();

    if (!db.Products.Any())
    {
        var category = new Category { Name = "Ноутбуки" };
        db.Categories.Add(category);
        db.Products.AddRange(
            new Product { Name = "Aspire Pro 14", Description = "Универсальный ноутбук для работы", Price = 79990m, Stock = 12, Category = category },
            new Product { Name = "VueBook Air", Description = "Лёгкий ноутбук для поездок", Price = 102500m, Stock = 8, Category = category },
            new Product { Name = "CodeMaster X", Description = "Производительная модель для разработки", Price = 134990m, Stock = 5, Category = category }
        );
        db.SaveChanges();
    }
}

app.Run();
