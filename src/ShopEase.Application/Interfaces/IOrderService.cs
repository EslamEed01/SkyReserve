using ShopEase.Application.DTOs.OrderDTos;

namespace ShopEase.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateOrderAsync(ShipmentDto shipmentDto, CancellationToken cancellationToken = default);
        Task<OrderResponse> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default);
        Task<bool> CancelOrderAsync(int orderId, CancellationToken cancellationToken = default);
        Task<bool> ApplyCouponAsync(int orderId, string couponCode, CancellationToken cancellationToken = default);
        Task<bool> IsOrderOwnedByCustomerAsync(int orderId, int customerId, CancellationToken cancellationToken = default);
        Task<int?> GetOrderIdByPaymentIntentAsync(string paymentIntentId, CancellationToken cancellationToken = default);
    }
}
