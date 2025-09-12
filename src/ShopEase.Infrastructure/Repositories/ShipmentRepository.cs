using Microsoft.EntityFrameworkCore;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;

namespace ShopEase.Infrastructure.Repositories
{
    public class ShipmentRepository : IShipmentRepository
    {

        private readonly ShopEaseDbContext _context;

        public ShipmentRepository(ShopEaseDbContext context)
        {
            _context = context;
        }
        public async Task<Shipment?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Shipments
                .FirstOrDefaultAsync(s => s.ShipmentId == id, cancellationToken);
        }

        public async Task<IEnumerable<Shipment>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Shipments.ToListAsync(cancellationToken);
        }

        public async Task AddAsync(Shipment shipment, CancellationToken cancellationToken = default)
        {
            await _context.Shipments.AddAsync(shipment, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(Shipment shipment, CancellationToken cancellationToken = default)
        {
            _context.Shipments.Update(shipment);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var shipment = await GetByIdAsync(id, cancellationToken);
            if (shipment != null)
            {
                _context.Shipments.Remove(shipment);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

    }
}
