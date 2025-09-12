using ShopEase.Domain.Entities;

namespace ShopEase.Domain.Interfaces.Repositories
{
    public interface ICouponRepository
    {
        Task<Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(string code, CancellationToken cancellationToken = default);
    }
}
