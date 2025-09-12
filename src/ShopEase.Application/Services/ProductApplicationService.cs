using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using ShopEase.Application.DTOs.ProductDTos;
using ShopEase.Application.Interfaces;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using System.Text.Json;

namespace ShopEase.Application.Services
{
    public class ProductApplicationService : IProductApplicationService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly IImageUploader _imageUploader;
        private readonly IDistributedCache _cache;
        private readonly ILogger<ProductApplicationService> _logger;

        public ProductApplicationService(
            IProductRepository productRepository,
            IMapper mapper,
            IImageUploader imageUploader,
            IDistributedCache cache,
            ILogger<ProductApplicationService> logger)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _imageUploader = imageUploader;
            _cache = cache;
            _logger = logger;
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            string cacheKey = $"product_{id}";

            var cachedProduct = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedProduct))
            {
                _logger.LogInformation("Product {ProductId} retrieved from cache", id);
                return JsonSerializer.Deserialize<ProductDto>(cachedProduct)!;
            }

            var product = await _productRepository.GetProductByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Product with ID {id} not found.");

            var productDto = _mapper.Map<ProductDto>(product);

            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
            };

            await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(productDto), cacheOptions);
            _logger.LogInformation("Product {ProductId} cached", id);

            return productDto;
        }

        public async Task<List<ProductDto>> GetAllProductsAsync(int page, int pageSize)
        {
            string cacheKey = $"products_page_{page}_size_{pageSize}";

            var cachedProducts = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedProducts))
            {
                _logger.LogInformation("Products page {Page} retrieved from cache", page);
                return JsonSerializer.Deserialize<List<ProductDto>>(cachedProducts)!;
            }

            var products = await _productRepository.GetAllProductsAsync(page, pageSize);
            var productDtos = _mapper.Map<List<ProductDto>>(products);

            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15)
            };

            await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(productDtos), cacheOptions);
            _logger.LogInformation("Products page {Page} cached", page);

            return productDtos;
        }

        public async Task AddProductAsync(CreateProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);

            if (dto.Image != null && dto.Image.Length > 0)
            {
                using var stream = dto.Image.OpenReadStream();
                var imageUrl = await _imageUploader.UploadAsync(stream, dto.Image.FileName);
                product.ImageUrl = imageUrl;
            }

            await _productRepository.AddProductAsync(product);

            await ClearProductListCaches();
            _logger.LogInformation("Product caches cleared after adding new product");
        }

        public async Task UpdateProductAsync(int id, UpdateProductDto dto)
        {
            var product = await _productRepository.GetProductByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException("Product not found");

            _mapper.Map(dto, product);

            if (dto.ImageUrl != null && dto.ImageUrl.Length > 0)
            {
                using var stream = dto.ImageUrl.OpenReadStream();
                var imageUrl = await _imageUploader.UploadAsync(stream, dto.ImageUrl.FileName);
                product.ImageUrl = imageUrl;
            }

            await _productRepository.UpdateProductAsync(product);

            await _cache.RemoveAsync($"product_{id}");
            await ClearProductListCaches();
            _logger.LogInformation("Product {ProductId} caches cleared after update", id);
        }

        public async Task DeleteProductAsync(int id)
        {
            await _productRepository.DeleteProductAsync(id);

            await _cache.RemoveAsync($"product_{id}");
            await ClearProductListCaches();
            _logger.LogInformation("Product {ProductId} caches cleared after deletion", id);
        }

        private async Task ClearProductListCaches()
        {
            for (int page = 1; page <= 10; page++)
            {
                for (int pageSize = 10; pageSize <= 50; pageSize += 10)
                {
                    await _cache.RemoveAsync($"products_page_{page}_size_{pageSize}");
                }
            }
        }
    }
}
