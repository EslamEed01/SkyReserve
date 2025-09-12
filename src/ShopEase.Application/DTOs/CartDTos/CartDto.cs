using System.ComponentModel.DataAnnotations.Schema;

namespace ShopEase.Application.DTOs.CartDTos
{
    public class CartDto
    {
        public int CartId { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
        public int CustomerId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        public int TotalItems => Items.Sum(item => item.Quantity);
        public int UniqueItems => Items.Count;

        public bool IsEmpty => !Items.Any();
        public decimal AverageItemPrice => Items.Any() ? Items.Average(i => i.UnitPrice) : 0;

        public CartSummary Summary => new()
        {
            TotalItems = TotalItems,
            UniqueItems = UniqueItems,
            SubTotal = TotalAmount,
            IsEmpty = IsEmpty
        };
    }


}
