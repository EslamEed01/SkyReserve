using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopEase.Domain.Entities
{
    public class Wishlist
    {

        [Key]
        public int WishlistId { get; set; }

        [ForeignKey("Customer")]
        public int CustomerId { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }


        public Customer Customer { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
