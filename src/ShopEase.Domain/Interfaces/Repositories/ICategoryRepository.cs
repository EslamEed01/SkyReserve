using ShopEase.Domain.Entities;

namespace ShopEase.Domain.Interfaces.Repositories
{
    public interface ICategoryRepository
    {

        Task<IEnumerable<Category>> GetAllCategoriesAsync(int page, int pageSize);
        Task<Category> GetCategoryByIdAsync(int categoryId);
        Task AddCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);
        Task DeleteCategoryAsync(int categoryId);
        Task<bool> CategoryExistsAsync(int categoryId);
        Task<IEnumerable<Category>> SearchProductsAsync(string searchTerm);
    }
}
