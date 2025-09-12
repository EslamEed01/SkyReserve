using Microsoft.EntityFrameworkCore.Storage;
using ShopEase.Application.Interfaces.Strategies;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;

namespace ShopEase.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {

        public IOrderRepository Orders { get; }
        public ICouponRepository Coupons { get; }
        public IProductRepository Products { get; }
        public IPaymentStrategy Payments { get; }


        private readonly ShopEaseDbContext _context;

        public UnitOfWork(ShopEaseDbContext context)
        {
            _context = context;
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }

}
