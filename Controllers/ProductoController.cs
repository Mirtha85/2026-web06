using Microsoft.AspNetCore.Mvc;
using GNstyle_n.Models;
using GNstyle_n.ViewModels;
using System.Linq;

namespace GNstyle_n.Controllers
{
    public class ProductoController : Controller
    {
        private readonly IProductoRepository _productoRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductoController(IProductoRepository productoRepository, ICategoryRepository categoryRepository)
        {
            _productoRepository = productoRepository;
            _categoryRepository = categoryRepository;
        }

        public IActionResult List(string? category, string? genero)
        {
            ViewBag.Categories = _categoryRepository.AllCategories;

            var productos = _productoRepository.AllProductos.AsQueryable();

            string currentCategory = "Todos los productos";

            if (!string.IsNullOrEmpty(category))
            {
                productos = productos.Where(p => p.Category != null && p.Category.CategoryName == category);
                currentCategory = category;
            }

            if (!string.IsNullOrEmpty(genero))
            {
                productos = productos.Where(p => p.Genero == genero);
                currentCategory = genero == "Unisex" ? "Unisex" : genero;
            }

            var viewModel = new ProductoListViewModel(productos.ToList(), currentCategory);
            return View(viewModel);
        }

        public IActionResult Details(int id)
        {
            var producto = _productoRepository.GetProductoById(id);
            if (producto == null) return NotFound();

            return View(producto);
        }
    }
}