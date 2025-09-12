using ShopEase.Domain.Entities.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopEase.Domain.Entities
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }

        [ForeignKey("Customer")]
        public int CustomerId { get; set; }

        [ForeignKey("Payment")]
        public int? PaymentId { get; set; }

        [ForeignKey("Shipment")]
        public int ShipmentId { get; set; }

        [ForeignKey("Coupon")]
        public int? CouponId { get; set; }

        [ForeignKey("OrderStatus")]
        public int StatusId { get; set; } = 1; // Default status is "Pending"


        [MaxLength(100)]
        public string? PaymentMethod { get; set; } = "stripe";

        [MaxLength(100)]
        public string? ShippingMethod { get; set; } = "delivery";


        public Customer Customer { get; set; } = null!;
        public Payment? Payment { get; set; }
        public Shipment? Shipment { get; set; }
        public Coupon? Coupon { get; set; }
        public OrderStatus Status { get; set; } = null!;
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public decimal? DiscountValue { get; private set; }
        public int? AppliedCouponId { get; private set; }

        public bool HasDiscount => DiscountValue.HasValue;

        public decimal GetTotalAfterDiscount()
        {
            var total = OrderItems.Sum(x => x.Price * x.Quantity);
            return DiscountValue.HasValue ? total - DiscountValue.Value : total;
        }
        public void ApplyDiscount(Discount discount)
        {
            if (HasDiscount)
                throw new InvalidOperationException("Discount already applied to this order.");

            if (discount.Amount <= 0)
                throw new ArgumentException("Discount amount must be greater than zero.");

            DiscountValue = discount.Amount;
            AppliedCouponId = discount.CouponId;
        }

    }
}
