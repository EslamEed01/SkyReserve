using ShopEase.Infrastructure.Data.SeedData;

namespace ShopEase.Infrastructure.Data.Seed
{
    public static class SeedData
    {
        public static async Task InitializeAsync(ShopEaseDbContext context)
        {
            if (!context.OrderStatuses.Any())
            {
                context.OrderStatuses.AddRange(SampleOrderStatuses.Get());
                await context.SaveChangesAsync();
            }

            if (!context.Products.Any())
            {
                context.Products.AddRange(SampleProducts.Get());
            }

            if (!context.Categories.Any())
            {
                context.Categories.AddRange(SampleCategories.Get());
            }

            if (!context.Customers.Any())
            {
                context.Customers.AddRange(SampleCustomer.Get());
            }

            await context.SaveChangesAsync();
        }
    }
}
