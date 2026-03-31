namespace GNstyle_n.Models
{
    public class CartItem
    {
        public Producto Producto { get; set; } = default!;
        public int Cantidad { get; set; }
    }
}