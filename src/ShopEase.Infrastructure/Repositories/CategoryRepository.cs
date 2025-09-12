using Microsoft.EntityFrameworkCore;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;

namespace ShopEase.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {

        private readonly ShopEaseDbContext _easeDbContext;

        public CategoryRepository(ShopEaseDbContext easeDbContext)
        {
            _easeDbContext = easeDbContext;
        }
        public async Task AddCategoryAsync(Category category)
        {
            await _easeDbContext.Categories.AddAsync(category);
            await _easeDbContext.SaveChangesAsync();
        }

        public async Task<bool> CategoryExistsAsync(int categoryId)
        {
            return await _easeDbContext.Categories.AnyAsync(c => c.CategoryId == categoryId);

        }

        public async Task DeleteCategoryAsync(int categoryId)
        {
            await _easeDbContext.Categories.Where(c => c.CategoryId == categoryId)
                .ExecuteDeleteAsync();
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync(int page, int pageSize)
        {
            return await _easeDbContext.Categories.AsNoTracking()
                 .Skip((page - 1) * pageSize)
                 .Take(pageSize)
                 .ToListAsync();

        }

        public async Task<Category> GetCategoryByIdAsync(int categoryId)
        {
            return await _easeDbContext.Categories
                        .AsNoTracking().FirstOrDefaultAsync(c => c.CategoryId == categoryId);
        }

        public async Task<IEnumerable<Category>> SearchProductsAsync(string searchTerm)
        {

            return await _easeDbContext.Categories
            .AsNoTracking()
            .Where(c => EF.Functions.ILike(c.CategoryName, $"%{searchTerm}%") || EF.Functions.ILike(c.Description, $"%{searchTerm}%"))
            .ToListAsync();
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            var tracked = await _easeDbContext.Categories.FindAsync(category.CategoryId);
            if (tracked != null)
            {
                _easeDbContext.Entry(tracked).CurrentValues.SetValues(category);
                await _easeDbContext.SaveChangesAsync();

            }
        }
    }
}
