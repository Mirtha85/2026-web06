using Microsoft.EntityFrameworkCore;
using GNstyle_n.Models;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// BASE DE DATOS (solo clientes)
builder.Services.AddDbContext<GNstyleDbContext>(options =>
    options.UseSqlite("Data Source=gnstyle.db"));

// 🔥 REPOSITORIOS
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductoRepository, MockProductoRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapDefaultControllerRoute();

app.Run();