namespace GNstyle_n.Models
{
    public class Producto
    {
        public int ProductoId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ShortDescription { get; set; }
        public string? LongDescription { get; set; }
        public string? Material { get; set; }           // antes AllergyInformation
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImagesUrl { get; set; }
        public bool IsFeatured { get; set; }            // antes IsPieOfTheWeek
        public bool InStock { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public string Genero { get; set; } = "Unisex";  // nuevo: Hombre, Mujer, Unisex
      
    }
}