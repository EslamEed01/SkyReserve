namespace ShopEase.Infrastructure.Data.Seed
{
    public static class DbSeeder
    {
        //public static async Task SeedUsersAsync(IServiceProvider serviceProvider)
        //{
        //    using var scope = serviceProvider.CreateScope();

        //    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        //    for (int i = 1; i <= 10; i++)
        //    {
        //        var email = $"user{i}@shopease.com";
        //        var user = await userManager.FindByEmailAsync(email);

        //        if (user == null)
        //        {
        //            var newUser = new ApplicationUser
        //            {
        //                UserName = email,
        //                Email = email,
        //                EmailConfirmed = true,
        //            };

        //            var password = $"User{i}@123";

        //            var result = await userManager.CreateAsync(newUser, password);

        //            if (!result.Succeeded)
        //            {
        //                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
        //                throw new Exception($"Failed to seed user: {errors}");
        //            }
        //        }
        //    }
        //}
    }
}
