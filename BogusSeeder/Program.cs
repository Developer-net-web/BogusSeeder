using BogusSeeder.Data.Models;
using BogusSeeder.Data.Seeders;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<CafeVirtualDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CafeVirtualDB"),
        sqlOptions => sqlOptions.UseCompatibilityLevel(120)
    ));

// Inyección de dependencias Seeders
builder.Services.AddTransient<UsuarioSeeder>();
builder.Services.AddTransient<ProductoSeeder>();
builder.Services.AddTransient<CategoriaSeeder>();
builder.Services.AddTransient<VentaSeeder>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
