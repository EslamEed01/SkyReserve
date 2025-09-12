using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopEase.Application.DTOs.ProductDTos
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string SKU { get; set; } = null!;
        public string? Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }

    }
}
