using Microsoft.EntityFrameworkCore;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;

namespace ShopEase.Infrastructure.Repositories
{
    public class CouponRepository : ICouponRepository
    {
        private readonly ShopEaseDbContext _context;

        public CouponRepository(ShopEaseDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await _context.Coupons
                .AnyAsync(c => c.Code == code && c.IsActive && c.EndDate >= DateTime.UtcNow, cancellationToken);
        }

        public async Task<Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            return await _context.Coupons
                .FirstOrDefaultAsync(c => c.Code == code, cancellationToken);
        }
    }
}
