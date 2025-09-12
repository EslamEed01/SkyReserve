using Microsoft.EntityFrameworkCore;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;

namespace ShopEase.Infrastructure.Repositories
{
    public class CustomerPreferenceRepository : ICustomerPreferenceRepository
    {

        private readonly ShopEaseDbContext _context;

        public CustomerPreferenceRepository(ShopEaseDbContext context)
        {
            _context = context;
        }

        public async Task<string?> GetDefaultPaymentMethodIdAsync(int customerId, CancellationToken cancellationToken = default)
        {
            return await _context.Customers
           .Where(c => c.CustomerId == customerId)
           .Select(c => c.DefaultPaymentMethod)
           .FirstOrDefaultAsync(cancellationToken);
        }




    }
}
