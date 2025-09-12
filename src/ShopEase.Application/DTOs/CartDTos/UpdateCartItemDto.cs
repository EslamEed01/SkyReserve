using System.ComponentModel.DataAnnotations;

namespace ShopEase.Application.DTOs.CartDTos
{
    public class UpdateCartItemDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

    }
}
