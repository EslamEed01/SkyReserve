using ShopEase.Domain.Entities;

namespace ShopEase.Application.Interfaces
{
    public interface ICurrentCustomerService
    {

        Task<Customer> GetCurrentCustomerAsync();
        Task<int> GetCurrentCustomerIdAsync();
    }
}
