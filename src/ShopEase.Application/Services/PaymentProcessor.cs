using ShopEase.Application.Interfaces.Strategies;

namespace ShopEase.Application.Services
{
    public class PaymentProcessor
    {

        private readonly Dictionary<string, IPaymentStrategy> _strategies;

        public PaymentProcessor(IEnumerable<IPaymentStrategy> strategies)
        {
            _strategies = strategies
           .GroupBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
             .ToDictionary(s => s.Name, StringComparer.OrdinalIgnoreCase);

        }

        public IPaymentStrategy GetStrategy(string paymentMethod)
        {
            if (_strategies.TryGetValue(paymentMethod, out var strategy))
                return strategy;

            throw new NotSupportedException($"Unsupported payment method: {paymentMethod}");
        }
    }
}
