using Microsoft.AspNetCore.Mvc;
using GNstyle_n.Models;
using GNstyle_n.Extensions;

namespace GNstyle_n.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductoRepository _productoRepository;

        public CartController(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetJson<ShoppingCart>("Cart") ?? new ShoppingCart();
            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart(int productoId)
        {
            var producto = _productoRepository.GetProductoById(productoId);
            if (producto != null)
            {
                var cart = HttpContext.Session.GetJson<ShoppingCart>("Cart") ?? new ShoppingCart();
                cart.AddItem(producto, 1);
                HttpContext.Session.SetJson("Cart", cart);
            }
            return RedirectToAction("Index", "Cart");
        }

        public IActionResult RemoveFromCart(int productoId)
        {
            var cart = HttpContext.Session.GetJson<ShoppingCart>("Cart") ?? new ShoppingCart();
            cart.RemoveItem(productoId);
            HttpContext.Session.SetJson("Cart", cart);
            return RedirectToAction("Index");
        }

        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove("Cart");
            return RedirectToAction("Index");
        }
    }
}