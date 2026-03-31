using Microsoft.AspNetCore.Mvc;
using GNstyle_n.Models;
using System.Linq;

namespace GNstyle_n.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductoRepository _productoRepository;
        private readonly ShoppingCart _shoppingCart;

        public CartController(IProductoRepository productoRepository, ShoppingCart shoppingCart)
        {
            _productoRepository = productoRepository;
            _shoppingCart = shoppingCart;
        }

        public IActionResult Index()
        {
            return View(_shoppingCart);
        }

        public IActionResult AddToCart(int id)
        {
            var producto = _productoRepository.AllProductos
                            .FirstOrDefault(p => p.ProductoId == id);

            if (producto != null)
            {
                _shoppingCart.AddItem(producto, 1);
            }

            return RedirectToAction("Index");
        }

        public IActionResult RemoveFromCart(int id)
        {
            _shoppingCart.RemoveItem(id);
            return RedirectToAction("Index");
        }

        public IActionResult ClearCart()
        {
            _shoppingCart.Clear();
            return RedirectToAction("Index");
        }
    }
}