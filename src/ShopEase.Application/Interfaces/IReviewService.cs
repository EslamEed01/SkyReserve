using ShopEase.Application.DTOs.ReviewDTOs;
using ShopEase.Domain.Entities;

namespace ShopEase.Application.Interfaces
{
    public interface IReviewService
    {

        Task<IEnumerable<ReviewWithCustomerDto>> GetProductReviewsAsync(int productId, int page, int pageSize);
        Task<Review?> GetReviewAsync(int reviewId);
        Task<Review> CreateReviewAsync(int productId, int customerId, Review review);
        Task<Review> UpdateReviewAsync(int reviewId, int customerId, Review updatedReview);
        Task DeleteReviewAsync(int reviewId, int customerId);
    }
}
