using Microsoft.EntityFrameworkCore;
using GNstyle_n.Models;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Base de datos (solo clientes)
builder.Services.AddDbContext<GNstyleDbContext>(options =>
    options.UseSqlite("Data Source=gnstyle.db"));

// Repositorios
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductoRepository, MockProductoRepository>();
builder.Services.AddScoped<ShoppingCart>();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// 🔥 ARRANQUE DIRECTO A PRODUCTOS
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Producto}/{action=List}/{id?}"
);

app.Run();