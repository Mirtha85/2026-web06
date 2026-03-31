using GNstyle_n.Models;

namespace GNstyle_n.ViewModels
{
    public class CartViewModel
    {
        public List<Producto> Items { get; set; } = new();
        public decimal Total => Items.Sum(i => i.Price);
    }
}