using ShopEase.Application.DTOs.Payment;
using Stripe;

namespace ShopEase.Application.Interfaces
{
    public interface IStripePayment
    {
        Task<PaymentIntent> CreatePaymentIntentAsync(long amount, string currency);
        Task<PaymentIntentResponse> CreatePaymentIntentForOrderAsync(CreatePaymentIntentRequest request);
    }
}
