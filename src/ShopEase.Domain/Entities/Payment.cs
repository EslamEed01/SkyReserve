using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopEase.Domain.Entities
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }
        public string? StripePaymentIntentId { get; set; }

        public DateTime PaymentDate { get; set; }

        [Required]
        [MaxLength(100)]
        public string PaymentMethod { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [ForeignKey("Customer")]
        public int CustomerId { get; set; }

        [MaxLength(255)]

        public Customer Customer { get; set; } = null!;
        public ICollection<Order> Orders { get; set; } = new List<Order>();

    }
}
