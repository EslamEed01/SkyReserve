using ShopEase.Application.DTOs.Payment;

namespace ShopEase.Application.Interfaces.Strategies
{
    public interface IPaymentStrategy
    {
        string Name { get; }
        Task<PaymentResult> ProcessPaymentAsync(decimal amount, string currency, string? paymentIntentId = null);
    }
}
