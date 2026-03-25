using System.ComponentModel.DataAnnotations;

namespace YumBlazor.Data.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        // Foreign key for Category
        public int CategoryId { get; set; }
        // Navigation property for related category
        public Category Category { get; set; } = null!;
    }
}