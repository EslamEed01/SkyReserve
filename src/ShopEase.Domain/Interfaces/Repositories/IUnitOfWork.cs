using Microsoft.EntityFrameworkCore.Storage;

namespace ShopEase.Domain.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }

}
