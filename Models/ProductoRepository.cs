namespace GNstyle_n.Models
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly GNstyleDbContext _context;

        public ProductoRepository(GNstyleDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Producto> AllProductos => _context.Productos.OrderBy(p => p.Name);

        public Producto? GetProductoById(int productoId)
        {
            return _context.Productos.FirstOrDefault(p => p.ProductoId == productoId);
        }
    }
}