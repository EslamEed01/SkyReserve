using ShopEase.Application.DTOs.ReviewDTOs;
using ShopEase.Application.Interfaces;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;

namespace ShopEase.Application.Services
{
    public class ReviewService : IReviewService
    {

        private readonly IReviewRepository _reviewRepository;
        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<Review> CreateReviewAsync(int productId, int customerId, Review review)
        {
            var purchaseTask = _reviewRepository.HasCustomerPurchasedProductAsync(productId, customerId);
            var existsTask = _reviewRepository.ExistsForCustomerAsync(productId, customerId);

            await Task.WhenAll(purchaseTask, existsTask);

            if (!await purchaseTask)
                throw new InvalidOperationException("You must purchase this product before reviewing it.");

            if (await existsTask)
                throw new InvalidOperationException("You have already reviewed this product.");

            review.ProductId = productId;
            review.CustomerId = customerId;
            review.CreatedAt = DateTime.UtcNow;

            await _reviewRepository.AddAsync(review);
            await _reviewRepository.SaveChangesAsync();

            return review;
        }

        public async Task DeleteReviewAsync(int reviewId, int customerId)
        {

            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (review == null)
                throw new KeyNotFoundException("Review not found.");

            if (review.CustomerId != customerId)
                throw new UnauthorizedAccessException("You cannot delete this review.");

            _reviewRepository.Delete(review);
            await _reviewRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<ReviewWithCustomerDto>> GetProductReviewsAsync(int productId, int page, int pageSize)
        {
            return await _reviewRepository.GetByProductIdAsync(productId, page, pageSize);
        }

        public async Task<Review?> GetReviewAsync(int reviewId)
        {
            return await _reviewRepository.GetByIdAsync(reviewId);
        }

        public async Task<Review> UpdateReviewAsync(int reviewId, int customerId, Review updatedReview)
        {
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (review == null)
                throw new KeyNotFoundException("Review not found.");

            if (review.CustomerId != customerId)
                throw new UnauthorizedAccessException("You cannot edit this review.");

            review.Rating = updatedReview.Rating;
            review.Title = updatedReview.Title;
            review.Body = updatedReview.Body;
            _reviewRepository.Update(review);
            await _reviewRepository.SaveChangesAsync();

            return review;
        }
    }
}
