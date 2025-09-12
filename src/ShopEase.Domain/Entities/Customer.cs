using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ShopEase.Domain.Entities
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [MaxLength(100)]
        public string FirstName { get; set; }

        [MaxLength(100)]
        public string LastName { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        [MaxLength(20)]
        public string PhoneNumber { get; set; }


        [ForeignKey("User")]
        public string UserId { get; set; }

        [MaxLength(100)]
        public string? DefaultPaymentMethod { get; set; }


        [MaxLength(100)]
        public string? DefaultShippingMethod { get; set; }


        // navigation properties


        public ApplicationUser User { get; set; } = null!;

        public ICollection<Cart> Carts { get; set; } = new List<Cart>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        [JsonIgnore]
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();




    }
}
