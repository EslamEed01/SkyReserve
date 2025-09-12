using Microsoft.EntityFrameworkCore;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;

namespace ShopEase.Infrastructure.Repositories
{
    public class CurrentCustomerRepository : ICurrentCustomerRepository
    {

        private readonly ShopEaseDbContext _easeDbContext;
        public CurrentCustomerRepository(ShopEaseDbContext easeDbContext)
        {
            _easeDbContext = easeDbContext;
        }

        public async Task<Customer> GetByUserIdAsync(string userId)
        {
            return await _easeDbContext.Customers
               .FirstOrDefaultAsync(c => c.UserId == userId);



        }
    }
}
