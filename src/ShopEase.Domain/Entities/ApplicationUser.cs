using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ShopEase.Domain.Entities
{
    public class ApplicationUser : IdentityUser<string>
    {
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        public bool IsDisabled { get; set; }


        public Customer? Customer { get; set; }

        public List<RefreshToken> RefreshTokens { get; set; } = [];

    }
}
