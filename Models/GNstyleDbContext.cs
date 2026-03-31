using Microsoft.EntityFrameworkCore;
using GNstyle_n.Models;

namespace GNstyle_n.Models
{
    public class GNstyleDbContext : DbContext
    {
        public GNstyleDbContext(DbContextOptions<GNstyleDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
    }
}