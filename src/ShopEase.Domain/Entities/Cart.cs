using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopEase.Domain.Entities
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }

        [ForeignKey("Customer")]
        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public decimal TotalAmount => CartItems?.Sum(item => item.Price * item.Quantity) ?? 0;

        [NotMapped]
        public int TotalItems => CartItems?.Sum(item => item.Quantity) ?? 0;

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
