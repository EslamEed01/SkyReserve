using ShopEase.Domain.Entities;
using System.Linq.Expressions;

namespace ShopEase.Domain.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<Order> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);
        Task<List<Order>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default);
        Task<Order> CreateOrderAsync(Order order, CancellationToken cancellationToken = default);
        Task UpdateAsync(Order order, CancellationToken cancellationToken = default);
        Task DeleteAsync(int orderId, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Expression<Func<Order, bool>> predicate, CancellationToken cancellationToken = default);
        Task<bool> IsOwnedByCustomerAsync(int orderId, int customerId, CancellationToken cancellationToken = default);
        Task<OrderStatus?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<Order> GetOrderForCustomerAsync(int orderId, int customerId, CancellationToken cancellationToken = default);
        Task<List<OrderStatus>> GetAllStatusesAsync(CancellationToken cancellationToken = default);
    }
}
