using GNstyle_n.Models;

namespace GNstyle_n.ViewModels
{
    public class ProductoListViewModel
    {
        public IEnumerable<Producto> Productos { get; }
        public string? CurrentCategory { get; }

        public ProductoListViewModel(IEnumerable<Producto> productos, string? currentCategory)
        {
            Productos = productos;
            CurrentCategory = currentCategory;
        }
    }
}