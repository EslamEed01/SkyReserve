using Microsoft.AspNetCore.Authorization;

namespace ShopEase.Infrastructure.Filters
{
    public class PermissionRequirement(string permission) : IAuthorizationRequirement
    {
        public string Permission { get; } = permission;
    }
}
