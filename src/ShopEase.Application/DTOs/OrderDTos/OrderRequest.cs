namespace ShopEase.Application.DTOs.OrderDTos
{
    public class OrderRequest
    {

        public string? PaymentMethod { get; set; }
        public string? ShippingMethod { get; set; }
        public string? CouponCode { get; set; }
    }
}
