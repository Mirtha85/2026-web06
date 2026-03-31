namespace GNstyle_n.Models
{
    public interface IProductoRepository
    {
        IEnumerable<Producto> AllProductos { get; }
        Producto? GetProductoById(int productoId);
    }
}