using ShopEase.Application.DTOs.Payment;
using ShopEase.Application.Interfaces;
using ShopEase.Application.Interfaces.Strategies;

namespace ShopEase.Infrastructure.ExternalServices.Payment.PaymentStrategies
{
    public class StripePaymentStrategy : IPaymentStrategy
    {
        private readonly IStripePayment _stripePayment;

        public StripePaymentStrategy(IStripePayment stripePayment)
        {
            _stripePayment = stripePayment;
        }

        public string Name => "Stripe";

        public async Task<PaymentResult> ProcessPaymentAsync(decimal amount, string currency, string? paymentIntentId = null)
        {
            try
            {
                var amountInCents = (long)(amount * 100);

                var paymentIntent = await _stripePayment.CreatePaymentIntentAsync(amountInCents, currency.ToLower());

                return PaymentResult.Success(paymentIntent.Id);
            }
            catch (Exception ex)
            {
                return PaymentResult.Failure($"Stripe payment failed: {ex.Message}");
            }
        }
    }
}
