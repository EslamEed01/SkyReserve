namespace ShopEase.Domain.Interfaces.Repositories
{
    public interface ICustomerPreferenceRepository
    {

        Task<string?> GetDefaultPaymentMethodIdAsync(int customerId, CancellationToken cancellationToken = default);
    }
}
