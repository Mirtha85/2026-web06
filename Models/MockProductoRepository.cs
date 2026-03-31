using System.Collections.Generic;
using System.Linq;

namespace GNstyle_n.Models
{
    public class MockProductoRepository : IProductoRepository
    {
        private readonly ICategoryRepository _categoryRepository;

        public MockProductoRepository(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public IEnumerable<Producto> AllProductos
        {
            get
            {
                var categories = _categoryRepository.AllCategories;

                return new List<Producto>
                {
                    new Producto { ProductoId = 1, Name = "Gorra Negra", ShortDescription = "Estilo urbano", Price = 25.90m, ImageUrl = "gorra-negra.jpg", IsFeatured = true, InStock = true, CategoryId = 1, Category = categories.FirstOrDefault(c => c.CategoryId == 1), Genero = "Unisex" },

                    new Producto { ProductoId = 2, Name = "Polera Blanca", ShortDescription = "Oversize moderna", Price = 35.50m, ImageUrl = "polera-blanca.jpg", IsFeatured = true, InStock = true, CategoryId = 2, Category = categories.FirstOrDefault(c => c.CategoryId == 2), Genero = "Mujer" },

                    new Producto { ProductoId = 3, Name = "Camisa Jeans", ShortDescription = "Clásica denim", Price = 45.00m, ImageUrl = "camisa-jeans.jpg", IsFeatured = true, InStock = true, CategoryId = 3, Category = categories.FirstOrDefault(c => c.CategoryId == 3), Genero = "Hombre" },

                    new Producto { ProductoId = 4, Name = "Gorra Roja", ShortDescription = "Estilo urbano", Price = 22.00m, ImageUrl = "gorra-roja.jpg", IsFeatured = true, InStock = true, CategoryId = 1, Category = categories.FirstOrDefault(c => c.CategoryId == 1), Genero = "Unisex" },

                    new Producto { ProductoId = 5, Name = "Polera Negra", ShortDescription = "Minimalista", Price = 30.00m, ImageUrl = "polera-negra.jpg", IsFeatured = true, InStock = true, CategoryId = 2, Category = categories.FirstOrDefault(c => c.CategoryId == 2), Genero = "Hombre" },

                    new Producto { ProductoId = 6, Name = "Camisa Oxford", ShortDescription = "Elegante casual", Price = 48.00m, ImageUrl = "camisa-oxford.jpg", IsFeatured = false, InStock = true, CategoryId = 3, Category = categories.FirstOrDefault(c => c.CategoryId == 3), Genero = "Hombre" },

                    new Producto { ProductoId = 7, Name = "Pantalón Cargo", ShortDescription = "Streetwear cómodo", Price = 55.00m, ImageUrl = "pantalon-cargo.jpg", IsFeatured = true, InStock = true, CategoryId = 4, Category = categories.FirstOrDefault(c => c.CategoryId == 4), Genero = "Hombre" },

                    new Producto { ProductoId = 8, Name = "Short Jeans", ShortDescription = "Verano casual", Price = 28.00m, ImageUrl = "short-jeans.jpg", IsFeatured = false, InStock = true, CategoryId = 4, Category = categories.FirstOrDefault(c => c.CategoryId == 4), Genero = "Mujer" },

                    new Producto { ProductoId = 9, Name = "Gorra Trucker", ShortDescription = "Estilo urbano", Price = 20.00m, ImageUrl = "gorra-trucker.jpg", IsFeatured = true, InStock = true, CategoryId = 1, Category = categories.FirstOrDefault(c => c.CategoryId == 1), Genero = "Unisex" },

                    new Producto { ProductoId = 10, Name = "Crop Top", ShortDescription = "Moda femenina", Price = 26.00m, ImageUrl = "crop-top.jpg", IsFeatured = true, InStock = true, CategoryId = 2, Category = categories.FirstOrDefault(c => c.CategoryId == 2), Genero = "Mujer" },

                    new Producto { ProductoId = 11, Name = "Camisa Lino", ShortDescription = "Fresca elegante", Price = 50.00m, ImageUrl = "camisa-lino.jpg", IsFeatured = false, InStock = true, CategoryId = 3, Category = categories.FirstOrDefault(c => c.CategoryId == 3), Genero = "Hombre" },

                    new Producto { ProductoId = 12, Name = "Jogger Gris", ShortDescription = "Comodidad total", Price = 40.00m, ImageUrl = "jogger-gris.jpg", IsFeatured = true, InStock = true, CategoryId = 4, Category = categories.FirstOrDefault(c => c.CategoryId == 4), Genero = "Unisex" },

                    new Producto { ProductoId = 13, Name = "Short Deportivo", ShortDescription = "Fitness", Price = 22.00m, ImageUrl = "short-deportivo.jpg", IsFeatured = false, InStock = true, CategoryId = 4, Category = categories.FirstOrDefault(c => c.CategoryId == 4), Genero = "Hombre" },

                    new Producto { ProductoId = 14, Name = "Gorra Dad", ShortDescription = "Casual básico", Price = 18.00m, ImageUrl = "gorra-dad.jpg", IsFeatured = false, InStock = true, CategoryId = 1, Category = categories.FirstOrDefault(c => c.CategoryId == 1), Genero = "Unisex" },

                    new Producto { ProductoId = 15, Name = "Manga Larga", ShortDescription = "Estilo urbano", Price = 32.00m, ImageUrl = "manga-larga.jpg", IsFeatured = true, InStock = true, CategoryId = 2, Category = categories.FirstOrDefault(c => c.CategoryId == 2), Genero = "Hombre" },

                    new Producto { ProductoId = 16, Name = "Camisa Cuadros", ShortDescription = "Clásica", Price = 44.00m, ImageUrl = "camisa-cuadros.jpg", IsFeatured = false, InStock = true, CategoryId = 3, Category = categories.FirstOrDefault(c => c.CategoryId == 3), Genero = "Hombre" },

                    new Producto { ProductoId = 17, Name = "Chino Azul", ShortDescription = "Elegante", Price = 52.00m, ImageUrl = "chino-azul.jpg", IsFeatured = true, InStock = true, CategoryId = 4, Category = categories.FirstOrDefault(c => c.CategoryId == 4), Genero = "Hombre" },

                    new Producto { ProductoId = 18, Name = "Short Cargo", ShortDescription = "Streetwear", Price = 29.00m, ImageUrl = "short-cargo.jpg", IsFeatured = false, InStock = true, CategoryId = 4, Category = categories.FirstOrDefault(c => c.CategoryId == 4), Genero = "Unisex" },

                    new Producto { ProductoId = 19, Name = "Visera Plana", ShortDescription = "Estilo urbano", Price = 21.00m, ImageUrl = "visera-plana.jpg", IsFeatured = true, InStock = true, CategoryId = 1, Category = categories.FirstOrDefault(c => c.CategoryId == 1), Genero = "Unisex" },

                    new Producto { ProductoId = 20, Name = "Tie Dye", ShortDescription = "Colorido", Price = 33.00m, ImageUrl = "tie-dye.jpg", IsFeatured = true, InStock = true, CategoryId = 2, Category = categories.FirstOrDefault(c => c.CategoryId == 2), Genero = "Unisex" }
                };
            }
        }

        public Producto? GetProductoById(int productoId)
        {
            return AllProductos.FirstOrDefault(p => p.ProductoId == productoId);
        }
    }
}