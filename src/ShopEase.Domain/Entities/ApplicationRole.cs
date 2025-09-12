using Microsoft.AspNetCore.Identity;

namespace ShopEase.Domain.Entities
{
    public class ApplicationRole : IdentityRole<string>
    {
        public bool IsDefault { get; set; }
        public bool IsDeleted { get; set; }

    }
}
