namespace ShopEase.Domain.Entities.ValueObjects
{
    public class Discount
    {
        public int CouponId { get; }
        public decimal Amount { get; }

        public Discount(int couponId, decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Discount amount must be positive.", nameof(amount));

            CouponId = couponId;
            Amount = amount;
        }
    }
}
