using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace magaza.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunlu")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 100000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0, 10000)]
        public int Stock { get; set; }

        public int CategoryId { get; set; }

        public string? ImageUrl { get; set; }
        public Category? Category { get; set; }
    }
}