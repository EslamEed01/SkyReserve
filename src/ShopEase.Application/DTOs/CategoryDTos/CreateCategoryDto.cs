using System.ComponentModel.DataAnnotations;

namespace ShopEase.Application.DTOs.CategoryDto
{
    public class CreateCategoryDto
    {

        [Required]
        [MaxLength(100)]
        public string CategoryName { get; set; }

        public string Description { get; set; }

        public DateTime PlacedAt { get; set; } = DateTime.UtcNow;
    }
}
