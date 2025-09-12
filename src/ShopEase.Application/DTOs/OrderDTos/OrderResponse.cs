namespace ShopEase.Application.DTOs.OrderDTos
{
    public class OrderResponse
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public int CustomerId { get; set; }
        public int ShipmentId { get; set; }
        public int? CouponId { get; set; }
        public int StatusId { get; set; }
        public List<OrderItemDto> OrderItems { get; set; } = new();
        public decimal? DiscountValue { get; set; }

        public decimal TotalAfterDiscount =>
            TotalPrice - (DiscountValue ?? 0);

        public string StatusMessage { get; set; } = "Order Pending for Payment";
        public string StatusName { get; set; } = "Pending";
    }
}
