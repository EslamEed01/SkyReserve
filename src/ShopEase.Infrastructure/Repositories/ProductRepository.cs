using Microsoft.EntityFrameworkCore;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;

namespace ShopEase.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {

        private readonly ShopEaseDbContext _easeDbContext;


        public ProductRepository(ShopEaseDbContext easeDbContext)
        {
            _easeDbContext = easeDbContext;
        }

        public async Task AddProductAsync(Product product)
        {
            await _easeDbContext.Products.AddAsync(product);
            await _easeDbContext.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int productId)
        {
            await _easeDbContext.Reviews
                .Where(r => r.ProductId == productId)
                .ExecuteDeleteAsync();

            await _easeDbContext.CartItems
                .Where(ci => ci.ProductId == productId)
                .ExecuteDeleteAsync();

            await _easeDbContext.OrderItems
                .Where(oi => oi.ProductId == productId)
                .ExecuteDeleteAsync();

            await _easeDbContext.Wishlists
                .Where(w => w.ProductId == productId)
                .ExecuteDeleteAsync();

            await _easeDbContext.Products
                .Where(p => p.ProductId == productId)
                .ExecuteDeleteAsync();

        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync(int page = 1, int pageSize = 20)
        {
            return await _easeDbContext.Products
               .AsNoTracking()
               .Skip((page - 1) * pageSize)
               .Take(pageSize)
               .ToListAsync();


        }

        public async Task<Product> GetProductByIdAsync(int productId)
        {
            return await _easeDbContext.Products.FindAsync(productId);
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int categoryId)
        {
            return await _easeDbContext.Products
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync();
        }


        public async Task<bool> ProductExistsAsync(int productId)
        {
            return await _easeDbContext.Products.AnyAsync(p => p.ProductId == productId);
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            return await _easeDbContext.Products
                .Where(p => EF.Functions.ILike(p.Name, $"%{searchTerm}%") || EF.Functions.ILike(p.Description, $"%{searchTerm}%"))
                .ToListAsync();
        }

        public async Task UpdateProductAsync(Product product)
        {
            var tracked = await _easeDbContext.Products.FindAsync(product.ProductId);
            if (tracked != null)
            {
                var entry = _easeDbContext.Entry(tracked);

                if (tracked.Name != product.Name)
                    tracked.Name = product.Name;

                if (tracked.SKU != product.SKU)
                    tracked.SKU = product.SKU;

                if (tracked.Description != product.Description)
                    tracked.Description = product.Description;

                if (tracked.Price != product.Price)
                    tracked.Price = product.Price;

                if (tracked.Stock != product.Stock)
                    tracked.Stock = product.Stock;

                if (tracked.ImageUrl != product.ImageUrl)
                    tracked.ImageUrl = product.ImageUrl;

                if (tracked.CategoryId != product.CategoryId)
                    tracked.CategoryId = product.CategoryId;

                if (entry.State == EntityState.Modified)
                {
                    await _easeDbContext.SaveChangesAsync();
                }
            }
        }

        public async Task DecreaseStockAsync(int productId, int quantity, CancellationToken cancellationToken = default)
        {
            var product = await _easeDbContext.Products
                .FromSqlRaw(@"SELECT * FROM ""Products"" WHERE ""ProductId"" = {0} FOR UPDATE", productId)
                .FirstOrDefaultAsync(cancellationToken);

            if (product == null)
                throw new InvalidOperationException($"Product with ID {productId} not found.");

            if (product.Stock < quantity)
                throw new InvalidOperationException($"Insufficient stock for product '{product.Name}'.");

            product.Stock -= quantity;

            await _easeDbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task IncreaseStockAsync(int productId, int quantity, CancellationToken cancellationToken = default)
        {
            var product = await _easeDbContext.Products
                .FromSqlRaw(@"SELECT * FROM ""Products"" WHERE ""ProductId"" = {0} FOR UPDATE", productId)
                .FirstOrDefaultAsync(cancellationToken);

            if (product == null)
                throw new InvalidOperationException($"Product with ID {productId} not found.");

            product.Stock += quantity;

            await _easeDbContext.SaveChangesAsync(cancellationToken);
        }

    }
}
