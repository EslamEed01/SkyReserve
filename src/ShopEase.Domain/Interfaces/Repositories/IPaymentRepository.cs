using ShopEase.Domain.Entities;

namespace ShopEase.Domain.Interfaces.Repositories
{
    public interface IPaymentRepository
    {
        Task<Payment> AddAsync(Payment payment, CancellationToken cancellationToken);
        Task<Payment?> GetByIdAsync(int paymentId, CancellationToken cancellationToken);
        Task<Payment?> GetByIdAsync(string StripePaymentIntent, CancellationToken cancellationToken);
        Task<IEnumerable<Payment>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken);
        Task UpdateAsync(Payment payment, CancellationToken cancellationToken);

    }
}
