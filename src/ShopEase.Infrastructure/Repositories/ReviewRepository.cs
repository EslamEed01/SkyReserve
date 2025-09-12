using Microsoft.EntityFrameworkCore;
using ShopEase.Application.DTOs.ReviewDTOs;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;

namespace ShopEase.Infrastructure.Repositories
{
    public class ReviewRepository : IReviewRepository
    {

        private readonly ShopEaseDbContext _context;

        public ReviewRepository(ShopEaseDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Review review)
        {
            await _context.Reviews.AddAsync(review);
        }

        public void Delete(Review review)
        {
            _context.Reviews.Remove(review);
        }

        public async Task<bool> ExistsForCustomerAsync(int productId, int customerId)
        {
            return await _context.Reviews.AnyAsync(r => r.ProductId == productId && r.CustomerId == customerId);
        }

        public async Task<Review?> GetByIdAsync(int reviewId)
        {
            return await _context.Reviews
                        .Include(r => r.Customer)
                        .FirstOrDefaultAsync(r => r.ReviewId == reviewId);
        }



        public async Task<IEnumerable<ReviewWithCustomerDto>> GetByProductIdAsync(int productId, int page, int pageSize)
        {
            return await _context.Reviews
                .AsNoTracking()
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(r => r.Customer)
                    .ThenInclude(c => c.User)
                .Select(r => new ReviewWithCustomerDto
                {
                    ReviewId = r.ReviewId,
                    Rating = r.Rating,
                    Title = r.Title,
                    Body = r.Body,
                    CreatedAt = r.CreatedAt,
                    ProductId = r.ProductId,
                    CustomerId = r.CustomerId,
                    CustomerName = r.Customer.User.UserName ?? "",
                    CustomerEmail = r.Customer.User.Email ?? ""
                })
                .ToListAsync();
        }

        public async Task<bool> HasCustomerPurchasedProductAsync(int productId, int customerId)
        {
            return await _context.OrderItems
                .Where(oi => oi.ProductId == productId)
                .AnyAsync(oi => oi.Order.CustomerId == customerId);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(Review review)
        {
            _context.Entry(review).State = EntityState.Modified;
            _context.Entry(review).Property(r => r.Rating).IsModified = true;
            _context.Entry(review).Property(r => r.Title).IsModified = true;
            _context.Entry(review).Property(r => r.Body).IsModified = true;
            _context.Entry(review).Property(r => r.ReviewId).IsModified = false;
            _context.Entry(review).Property(r => r.CreatedAt).IsModified = false;
            _context.Entry(review).Property(r => r.CustomerId).IsModified = false;
            _context.Entry(review).Property(r => r.ProductId).IsModified = false;
        }
    }
}
