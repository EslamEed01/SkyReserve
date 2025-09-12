using ShopEase.Application.Abstraction;
using ShopEase.Application.DTOs.Contract.Roles;

namespace ShopEase.Application.Interfaces
{
    public interface IRoleService
    {

        Task<IEnumerable<RoleResponse>> GetAllAsync(bool? includeDisabled = false, CancellationToken cancellationToken = default);
        Task<Result<RoleDetailResponse>> GetAsync(string id);
        Task<Result<RoleDetailResponse>> AddAsync(RoleRequest request);
        Task<Result> UpdateAsync(string id, RoleRequest request);
        Task<Result> ToggleStatusAsync(string id);
    }
}
