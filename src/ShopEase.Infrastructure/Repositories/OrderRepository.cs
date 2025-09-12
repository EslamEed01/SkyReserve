using Microsoft.EntityFrameworkCore;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;
using System.Linq.Expressions;

namespace ShopEase.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ShopEaseDbContext _context;

        public OrderRepository(ShopEaseDbContext context)
        {
            _context = context;
        }

        public async Task<Order> CreateOrderAsync(Order order, CancellationToken cancellationToken = default)
        {
            await _context.Orders.AddAsync(order, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return order;
        }

        public async Task DeleteAsync(int orderId, CancellationToken cancellationToken = default)
        {
            await _context.Orders
                .Where(o => o.OrderId == orderId)
                .ExecuteDeleteAsync(cancellationToken);
        }

        public Task<bool> ExistsAsync(Expression<Func<Order, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return _context.Orders.AnyAsync(predicate, cancellationToken);
        }

        public async Task<List<Order>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default)
        {
            return await _context.Orders
                .Where(o => o.CustomerId == customerId)
                .Include(o => o.OrderItems)
                .Include(o => o.Status)
                .ToListAsync(cancellationToken);
        }

        public async Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.Status)
                .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);
        }

        public async Task<OrderStatus?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _context.OrderStatuses
                .FirstOrDefaultAsync(s => s.Name == name, cancellationToken);
        }

        public async Task<Order> GetOrderForCustomerAsync(int orderId, int customerId, CancellationToken cancellationToken = default)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.Status)
                .FirstOrDefaultAsync(o => o.OrderId == orderId && o.CustomerId == customerId, cancellationToken);
        }

        public async Task<bool> IsOwnedByCustomerAsync(int orderId, int customerId, CancellationToken cancellationToken = default)
        {
            return await _context.Orders.AnyAsync(o => o.OrderId == orderId && o.CustomerId == customerId, cancellationToken);
        }

        public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<OrderStatus>> GetAllStatusesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.OrderStatuses.ToListAsync(cancellationToken);
        }
    }
}
