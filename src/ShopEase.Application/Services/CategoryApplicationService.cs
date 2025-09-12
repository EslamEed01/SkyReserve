using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using ShopEase.Application.DTOs.CategoryDto;
using ShopEase.Application.DTOs.CategoryDtos;
using ShopEase.Application.Interfaces;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using System.Text.Json;

namespace ShopEase.Application.Services
{
    public class CategoryApplicationService : ICategoryApplicationService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly IDistributedCache _cache;
        private readonly ILogger<CategoryApplicationService> _logger;

        public CategoryApplicationService(
            ICategoryRepository categoryRepository,
            IMapper mapper,
            IDistributedCache cache,
            ILogger<CategoryApplicationService> logger)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _cache = cache;
            _logger = logger;
        }

        public async Task<List<CateDto>> GetAllCategoriesAsync(int page, int pageSize)
        {
            string cacheKey = $"categories_page_{page}_size_{pageSize}";
            var cachedCategories = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedCategories))
            {
                _logger.LogInformation("Categories page {Page} retrieved from cache", page);
                return JsonSerializer.Deserialize<List<CateDto>>(cachedCategories)!;
            }

            var categories = await _categoryRepository.GetAllCategoriesAsync(page, pageSize);
            var categoryDtos = _mapper.Map<List<CateDto>>(categories);

            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15)
            };

            await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(categoryDtos), cacheOptions);
            _logger.LogInformation("Categories page {Page} cached", page);

            return categoryDtos;
        }

        public async Task<CateDto> GetCategoryByIdAsync(int id)
        {
            string cacheKey = $"category_{id}";
            var cachedCategory = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedCategory))
            {
                _logger.LogInformation("Category {CategoryId} retrieved from cache", id);
                return JsonSerializer.Deserialize<CateDto>(cachedCategory)!;
            }

            var category = await _categoryRepository.GetCategoryByIdAsync(id);
            if (category == null)
                throw new KeyNotFoundException($"Category with ID {id} not found.");

            var categoryDto = _mapper.Map<CateDto>(category);

            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
            };

            await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(categoryDto), cacheOptions);
            _logger.LogInformation("Category {CategoryId} cached", id);

            return categoryDto;
        }

        public async Task AddCategoryAsync(CreateCategoryDto dto)
        {
            var category = _mapper.Map<Category>(dto);
            await _categoryRepository.AddCategoryAsync(category);

            await ClearCategoryListCaches();
            _logger.LogInformation("Category caches cleared after adding new category");
        }

        public async Task UpdateCategoryAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _categoryRepository.GetCategoryByIdAsync(id);
            if (category == null)
                throw new KeyNotFoundException("Category not found");

            _mapper.Map(dto, category);
            await _categoryRepository.UpdateCategoryAsync(category);

            await _cache.RemoveAsync($"category_{id}");
            await ClearCategoryListCaches();
            _logger.LogInformation("Category {CategoryId} caches cleared after update", id);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            await _categoryRepository.DeleteCategoryAsync(id);

            await _cache.RemoveAsync($"category_{id}");
            await ClearCategoryListCaches();
            _logger.LogInformation("Category {CategoryId} caches cleared after deletion", id);
        }

        private async Task ClearCategoryListCaches()
        {
            // Clear common pagination caches (first 10 pages, page sizes 10-50)
            for (int page = 1; page <= 10; page++)
            {
                for (int pageSize = 10; pageSize <= 50; pageSize += 10)
                {
                    await _cache.RemoveAsync($"categories_page_{page}_size_{pageSize}");
                }
            }
        }
    }
}
