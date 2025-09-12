using ShopEase.Application.DTOs.ReviewDTOs;
using ShopEase.Domain.Entities;

namespace ShopEase.Domain.Interfaces.Repositories
{
    public interface IReviewRepository
    {
        Task<IEnumerable<ReviewWithCustomerDto>> GetByProductIdAsync(int productId, int page, int pageSize);
        Task<Review?> GetByIdAsync(int reviewId);
        Task AddAsync(Review review);
        void Update(Review review);
        void Delete(Review review);
        Task<bool> ExistsForCustomerAsync(int productId, int customerId);
        Task<bool> HasCustomerPurchasedProductAsync(int productId, int customerId);
        Task SaveChangesAsync();
    }
}
