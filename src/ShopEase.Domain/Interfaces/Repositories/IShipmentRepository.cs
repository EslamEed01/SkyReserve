using ShopEase.Domain.Entities;

namespace ShopEase.Domain.Interfaces.Repositories
{
    public interface IShipmentRepository
    {
        Task<Shipment?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Shipment>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(Shipment shipment, CancellationToken cancellationToken = default);
        Task UpdateAsync(Shipment shipment, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
