using ShopEase.Domain.Entities;

namespace ShopEase.Domain.Interfaces.Repositories
{
    public interface ICustomerRepository
    {

        Task<Customer> AddCustomerAsync(Customer customer);
    }
}
