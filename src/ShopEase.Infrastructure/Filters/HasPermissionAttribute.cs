using Microsoft.AspNetCore.Authorization;

namespace ShopEase.Infrastructure.Filters
{
    public class HasPermissionAttribute(string permission) : AuthorizeAttribute(permission)
    {
    }
}
