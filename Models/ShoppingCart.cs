using System.Linq;

namespace GNstyle_n.Models
{
    public class ShoppingCart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();

        public decimal Total => Items.Sum(i => i.Producto.Price * i.Cantidad);

        public void AddItem(Producto producto, int cantidad)
        {
            var existing = Items.FirstOrDefault(i => i.Producto.ProductoId == producto.ProductoId);

            if (existing != null)
            {
                existing.Cantidad += cantidad;
            }
            else
            {
                Items.Add(new CartItem
                {
                    Producto = producto, // 🔥 AQUÍ VA TODO EL PRODUCTO
                    Cantidad = cantidad
                });
            }
        }

        public void RemoveItem(int productoId)
        {
            var item = Items.FirstOrDefault(i => i.Producto.ProductoId == productoId);
            if (item != null)
            {
                Items.Remove(item);
            }
        }

        public void Clear()
        {
            Items.Clear();
        }
    }
}