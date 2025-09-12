using ShopEase.Domain.Entities;

namespace ShopEase.Domain.Interfaces.Repositories
{
    public interface ICurrentCustomerRepository
    {
        Task<Customer> GetByUserIdAsync(string userId);


    }
}
