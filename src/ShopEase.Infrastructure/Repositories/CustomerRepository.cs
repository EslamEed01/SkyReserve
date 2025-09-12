using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;

namespace ShopEase.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ShopEaseDbContext _easeDbContext;

        public CustomerRepository(ShopEaseDbContext easeDbContext)
        {
            _easeDbContext = easeDbContext;
        }


        public async Task<Customer> AddCustomerAsync(Customer customer)
        {
            await _easeDbContext.Customers.AddAsync(customer);
            await _easeDbContext.SaveChangesAsync();
            return customer;
        }
    }
}
