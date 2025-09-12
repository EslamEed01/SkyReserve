using System.ComponentModel.DataAnnotations.Schema;

namespace ShopEase.Application.DTOs.CartDTos
{
    public class CartItemDto
    {
        public int CartItemId { get; set; }
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImageUrl { get; set; }
        public string ProductSku { get; set; } = string.Empty;
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalPrice => UnitPrice * Quantity;

        public int AvailableStock { get; set; }
    }
}
