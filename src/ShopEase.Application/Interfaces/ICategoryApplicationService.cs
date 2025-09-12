using ShopEase.Application.DTOs.CategoryDto;
using ShopEase.Application.DTOs.CategoryDtos;

namespace ShopEase.Application.Interfaces
{
    public interface ICategoryApplicationService
    {
        Task<List<CateDto>> GetAllCategoriesAsync(int page, int pageSize);
        Task<CateDto> GetCategoryByIdAsync(int id);
        Task AddCategoryAsync(CreateCategoryDto dto);
        Task UpdateCategoryAsync(int id, UpdateCategoryDto dto);
        Task DeleteCategoryAsync(int id);

    }
}
