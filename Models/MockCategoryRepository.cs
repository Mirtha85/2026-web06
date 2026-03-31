namespace GNstyle_n.Models
{
    public class MockCategoryRepository : ICategoryRepository
    {
        public IEnumerable<Category> AllCategories =>
            new List<Category>
            {
                new Category { CategoryId = 1, CategoryName = "Gorras" },
                new Category { CategoryId = 2, CategoryName = "Poleras" },
                new Category { CategoryId = 3, CategoryName = "Camisas" },
                new Category { CategoryId = 4, CategoryName = "Pantalones" },
                new Category { CategoryId = 5, CategoryName = "Shorts" }
            };
    }
}
