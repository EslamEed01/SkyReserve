using Microsoft.EntityFrameworkCore;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;

namespace ShopEase.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {

        private readonly ShopEaseDbContext _context;

        public PaymentRepository(ShopEaseDbContext context)
        {
            _context = context;
        }

        public async Task<Payment> AddAsync(Payment payment, CancellationToken cancellationToken)
        {
            await _context.Payments.AddAsync(payment, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return payment;
        }

        public async Task<IEnumerable<Payment>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken)
        {
            return await _context.Payments
           .Where(p => p.CustomerId == customerId)
           .Include(p => p.Orders)
           .ToListAsync(cancellationToken);
        }

        public async Task<Payment?> GetByIdAsync(int paymentId, CancellationToken cancellationToken)
        {
            return await _context.Payments
             .Include(p => p.Customer)
             .Include(p => p.Orders)
             .FirstOrDefaultAsync(p => p.PaymentId == paymentId, cancellationToken);
        }


        public async Task<Payment?> GetByIdAsync(string StripePaymentIntent, CancellationToken cancellationToken)
        {
            return await _context.Payments
             .Include(p => p.Customer)
             .Include(p => p.Orders)
             .FirstOrDefaultAsync(p => p.StripePaymentIntentId == StripePaymentIntent, cancellationToken);
        }

        public async Task<Payment?> GetByPaymentIntentIdAsync(string paymentIntentId, CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .Include(p => p.Customer)
                .Include(p => p.Orders)
                .FirstOrDefaultAsync(p => p.StripePaymentIntentId == paymentIntentId, cancellationToken);
        }

        public async Task UpdateAsync(Payment payment, CancellationToken cancellationToken)
        {
            _context.Payments.Update(payment);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
