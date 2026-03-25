using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YumBlazor.Data.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required(ErrorMessage="Please enter name...")]
        public string Name { get; set; } = string.Empty;
        //public string Description { get; set; } = string.Empty;
        //public string ImageUrl { get; set; } = string.Empty;
        // Navigation property for related products
        [NotMapped]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
