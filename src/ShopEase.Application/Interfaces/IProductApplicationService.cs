using ShopEase.Application.DTOs.ProductDTos;

namespace ShopEase.Application.Interfaces
{
    public interface IProductApplicationService
    {

        Task<List<ProductDto>> GetAllProductsAsync(int page, int pageSize);
        Task<ProductDto> GetProductByIdAsync(int id);
        Task AddProductAsync(CreateProductDto dto);
        Task UpdateProductAsync(int id, UpdateProductDto dto);
        Task DeleteProductAsync(int id);
    }

}

