using System.ComponentModel.DataAnnotations;

namespace GravityBackend.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; }

        public string Category { get; set; } = string.Empty;
    }
}
