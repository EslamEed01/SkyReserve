using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopEase.Domain.Entities
{
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        public int Rating { get; set; }

        [MaxLength(100)]
        public string Title { get; set; }

        public string Body { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [ForeignKey("Customer")]
        public int CustomerId { get; set; }


        public Product Product { get; set; } = null!;
        public Customer Customer { get; set; } = null!;
    }
}
