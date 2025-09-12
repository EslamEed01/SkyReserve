using ShopEase.Application.DTOs.Payment;
using ShopEase.Application.Interfaces.Strategies;

namespace ShopEase.Infrastructure.ExternalServices.Payment.PaymentStrategies
{
    public class CashOnDeliveryStrategy : IPaymentStrategy
    {
        public string Name => "CashOnDelivery";

        public Task<PaymentResult> ProcessPaymentAsync(decimal amount, string currency, string? paymentIntentId = null)
        {
            var transactionId = $"COD_{Guid.NewGuid():N}";
            return Task.FromResult(PaymentResult.Success(transactionId));
        }
    }
}
