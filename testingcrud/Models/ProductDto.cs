using System.ComponentModel.DataAnnotations;

namespace testingcrud.Models
{
    public class ProductDto
    {
        [ Required,MaxLength(100)]
        public string Name { get; set; } = "";

        [Required, MaxLength(100)]
        public string Brand { get; set; }

        [Required,  MaxLength(100)]
        public string Category { get; set; } = "";
        [Required]
        public decimal Price { get; set; }
        [Required]
        public string Description { get; set; } = "";
        public IFormFile? ImageFileName { get; set; }

    }
}
