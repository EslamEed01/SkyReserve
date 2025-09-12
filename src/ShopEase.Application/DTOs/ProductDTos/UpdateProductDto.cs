using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ShopEase.Application.DTOs.ProductDTos
{
    public class UpdateProductDto
    {

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string SKU { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        public IFormFile ImageUrl { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        public int? CategoryId { get; set; }

    }
}
