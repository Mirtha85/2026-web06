using GNstyle_n.Models;

namespace GNstyle_n.Models
{
    public static class DbInitializer
    {
        public static void Seed(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<GNstyleDbContext>();

            if (context.Productos.Any()) return; // ya tiene datos

            // CATEGORÍAS (ya las teníamos)
            var categories = new List<Category>
            {
                new Category { CategoryId = 1, CategoryName = "Gorras" },
                new Category { CategoryId = 2, CategoryName = "Poleras" },
                new Category { CategoryId = 3, CategoryName = "Camisas" },
                new Category { CategoryId = 4, CategoryName = "Pantalones" },
                new Category { CategoryId = 5, CategoryName = "Shorts" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            // 25 PRODUCTOS (22 nuevos + 3 originales)
            var productos = new List<Producto>
            {
                // Producto 1-3 (originales)
                new Producto { ProductoId = 1, Name = "Gorra Casual Negra", ShortDescription = "Gorra urbana premium", Price = 25.90m, ImageUrl = "images/gorra-negra.jpg", IsFeatured = true, InStock = true, CategoryId = 1, Genero = "Unisex" },
                new Producto { ProductoId = 2, Name = "Polera Oversize Blanca", ShortDescription = "Polera cómoda streetwear", Price = 35.50m, ImageUrl = "images/polera-blanca.jpg", IsFeatured = false, InStock = true, CategoryId = 2, Genero = "Mujer" },
                new Producto { ProductoId = 3, Name = "Camisa Jeans Hombre", ShortDescription = "Camisa clásica denim", Price = 45.00m, ImageUrl = "images/camisa-jeans.jpg", IsFeatured = true, InStock = true, CategoryId = 3, Genero = "Hombre" },

                // 22 PRODUCTOS NUEVOS
                new Producto { ProductoId = 4, Name = "Gorra Snapback Roja", ShortDescription = "Estilo urbano premium", Price = 28.90m, ImageUrl = "images/gorra-roja.jpg", IsFeatured = true, InStock = true, CategoryId = 1, Genero = "Unisex" },
                new Producto { ProductoId = 5, Name = "Polera Básica Negra", ShortDescription = "100% algodón orgánico", Price = 22.50m, ImageUrl = "images/polera-negra.jpg", IsFeatured = false, InStock = true, CategoryId = 2, Genero = "Hombre" },
                new Producto { ProductoId = 6, Name = "Camisa Oxford Azul", ShortDescription = "Look formal casual", Price = 48.00m, ImageUrl = "images/camisa-oxford.jpg", IsFeatured = false, InStock = true, CategoryId = 3, Genero = "Mujer" },
                new Producto { ProductoId = 7, Name = "Pantalón Cargo Beige", ShortDescription = "Estilo militar moderno", Price = 55.90m, ImageUrl = "images/pantalon-cargo.jpg", IsFeatured = true, InStock = true, CategoryId = 4, Genero = "Hombre" },
                new Producto { ProductoId = 8, Name = "Short Jeans Mujer", ShortDescription = "Corte slim fit", Price = 32.90m, ImageUrl = "images/short-jeans.jpg", IsFeatured = false, InStock = true, CategoryId = 5, Genero = "Mujer" },
                new Producto { ProductoId = 9, Name = "Gorra Trucker Blanca", ShortDescription = "Look veraniego", Price = 24.90m, ImageUrl = "images/gorra-trucker.jpg", IsFeatured = true, InStock = true, CategoryId = 1, Genero = "Unisex" },
                new Producto { ProductoId = 10, Name = "Polera Crop Top Negra", ShortDescription = "Tendencia street", Price = 29.90m, ImageUrl = "images/crop-top.jpg", IsFeatured = false, InStock = true, CategoryId = 2, Genero = "Mujer" },
                new Producto { ProductoId = 11, Name = "Camisa Lino Beige", ShortDescription = "Frescura veraniega", Price = 52.00m, ImageUrl = "images/camisa-lino.jpg", IsFeatured = false, InStock = true, CategoryId = 3, Genero = "Hombre" },
                new Producto { ProductoId = 12, Name = "Pantalón Jogger Gris", ShortDescription = "Comodidad total", Price = 42.90m, ImageUrl = "images/jogger-gris.jpg", IsFeatured = true, InStock = true, CategoryId = 4, Genero = "Unisex" },
                new Producto { ProductoId = 13, Name = "Short Deportivo Negro", ShortDescription = "Para gym o calle", Price = 27.90m, ImageUrl = "images/short-deportivo.jpg", IsFeatured = false, InStock = true, CategoryId = 5, Genero = "Hombre" },
                new Producto { ProductoId = 14, Name = "Gorra Dad Hat Verde", ShortDescription = "Estilo relajado", Price = 23.90m, ImageUrl = "images/gorra-dad.jpg", IsFeatured = true, InStock = true, CategoryId = 1, Genero = "Unisex" },
                new Producto { ProductoId = 15, Name = "Polera Manga Larga Blanca", ShortDescription = "Versátil invierno", Price = 38.50m, ImageUrl = "images/manga-larga.jpg", IsFeatured = false, InStock = true, CategoryId = 2, Genero = "Mujer" },
                new Producto { ProductoId = 16, Name = "Camisa Cuadros Roja", ShortDescription = "Look casual", Price = 44.90m, ImageUrl = "images/camisa-cuadros.jpg", IsFeatured = true, InStock = true, CategoryId = 3, Genero = "Hombre" },
                new Producto { ProductoId = 17, Name = "Pantalón Chino Azul", ShortDescription = "Elegancia diaria", Price = 49.90m, ImageUrl = "images/chino-azul.jpg", IsFeatured = false, InStock = true, CategoryId = 4, Genero = "Mujer" },
                new Producto { ProductoId = 18, Name = "Short Cargo Beige", ShortDescription = "Estilo utility", Price = 31.90m, ImageUrl = "images/short-cargo.jpg", IsFeatured = false, InStock = true, CategoryId = 5, Genero = "Unisex" },
                new Producto { ProductoId = 19, Name = "Gorra Visera Plana Negra", ShortDescription = "Street premium", Price = 29.90m, ImageUrl = "images/visera-plana.jpg", IsFeatured = true, InStock = true, CategoryId = 1, Genero = "Hombre" },
                new Producto { ProductoId = 20, Name = "Polera Tie-Dye", ShortDescription = "Tendencia verano", Price = 33.90m, ImageUrl = "images/tie-dye.jpg", IsFeatured = false, InStock = true, CategoryId = 2, Genero = "Mujer" },
                new Producto { ProductoId = 21, Name = "Camisa Denim Oversize", ShortDescription = "Look urbano", Price = 47.90m, ImageUrl = "images/denim-oversize.jpg", IsFeatured = true, InStock = true, CategoryId = 3, Genero = "Unisex" },
                new Producto { ProductoId = 22, Name = "Pantalón Wide Leg Negro", ShortDescription = "Estilo elegante", Price = 58.90m, ImageUrl = "images/wide-leg.jpg", IsFeatured = false, InStock = true, CategoryId = 4, Genero = "Mujer" },
                new Producto { ProductoId = 23, Name = "Short Bermuda Beige", ShortDescription = "Comodidad verano", Price = 29.90m, ImageUrl = "images/bermuda.jpg", IsFeatured = false, InStock = true, CategoryId = 5, Genero = "Hombre" },
                new Producto { ProductoId = 24, Name = "Gorra Bucket Hat", ShortDescription = "Trend 2026", Price = 26.90m, ImageUrl = "images/bucket.jpg", IsFeatured = true, InStock = true, CategoryId = 1, Genero = "Unisex" },
                new Producto { ProductoId = 25, Name = "Polera Gym Fit Gris", ShortDescription = "Rendimiento máximo", Price = 31.90m, ImageUrl = "images/gym-fit.jpg", IsFeatured = false, InStock = true, CategoryId = 2, Genero = "Hombre" }
            };

            context.Productos.AddRange(productos);
            context.SaveChanges();
        }
    }
}