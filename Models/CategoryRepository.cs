namespace GNstyle_n.Models
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly GNstyleDbContext _context;

        public CategoryRepository(GNstyleDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Category> AllCategories => _context.Categories.OrderBy(c => c.CategoryName);
    }
}