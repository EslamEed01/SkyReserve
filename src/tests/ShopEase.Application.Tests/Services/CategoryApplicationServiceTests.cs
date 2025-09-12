using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Moq;
using ShopEase.Application.DTOs.CategoryDto;
using ShopEase.Application.DTOs.CategoryDtos;
using ShopEase.Application.Services;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using Xunit;

namespace ShopEase.Application.Tests.Services
{
    public class CategoryApplicationServiceTests
    {
        private readonly Mock<ICategoryRepository> _mockCategoryRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IDistributedCache> _mockCache;
        private readonly Mock<ILogger<CategoryApplicationService>> _mockLogger;
        private readonly CategoryApplicationService _categoryApplicationService;

        public CategoryApplicationServiceTests()
        {
            _mockCategoryRepository = new Mock<ICategoryRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockCache = new Mock<IDistributedCache>();
            _mockLogger = new Mock<ILogger<CategoryApplicationService>>();

            _categoryApplicationService = new CategoryApplicationService(
                _mockCategoryRepository.Object,
                _mockMapper.Object,
                _mockCache.Object,
                _mockLogger.Object);
        }


        [Fact]
        public async Task AddCategoryAsync_WithValidData_ShouldAddCategory()
        {
            // Arrange
            var createCategoryDto = new CreateCategoryDto
            {
                CategoryName = "Books",
                Description = "Book items"
            };
            var category = new Category
            {
                CategoryName = "Books",
                Description = "Book items",
                Products = new List<Product>()
            };

            _mockMapper.Setup(x => x.Map<Category>(createCategoryDto))
                .Returns(category);
            _mockCategoryRepository.Setup(x => x.AddCategoryAsync(category))
                .Returns(Task.CompletedTask);

            // Mock cache removal for clearing cache
            _mockCache.Setup(x => x.RemoveAsync(It.IsAny<string>(), default))
                .Returns(Task.CompletedTask);

            // Act
            await _categoryApplicationService.AddCategoryAsync(createCategoryDto);

            // Assert
            _mockCategoryRepository.Verify(x => x.AddCategoryAsync(It.IsAny<Category>()), Times.Once);
            // Verify cache clearing (should be called multiple times for different page/size combinations)
            _mockCache.Verify(x => x.RemoveAsync(It.IsAny<string>(), default), Times.AtLeastOnce);
        }

        [Fact]
        public async Task UpdateCategoryAsync_WithValidData_ShouldUpdateCategory()
        {
            // Arrange
            var categoryId = 1;
            var updateCategoryDto = new UpdateCategoryDto
            {
                CategoryName = "Updated Electronics",
                Description = "Updated description"
            };
            var existingCategory = new Category
            {
                CategoryId = categoryId,
                CategoryName = "Electronics",
                Description = "Original description",
                Products = new List<Product>()
            };

            _mockCategoryRepository.Setup(x => x.GetCategoryByIdAsync(categoryId))
                .ReturnsAsync(existingCategory);
            _mockMapper.Setup(x => x.Map(updateCategoryDto, existingCategory));
            _mockCategoryRepository.Setup(x => x.UpdateCategoryAsync(existingCategory))
                .Returns(Task.CompletedTask);

            // Mock cache removal
            _mockCache.Setup(x => x.RemoveAsync(It.IsAny<string>(), default))
                .Returns(Task.CompletedTask);

            // Act
            await _categoryApplicationService.UpdateCategoryAsync(categoryId, updateCategoryDto);

            // Assert
            _mockCategoryRepository.Verify(x => x.UpdateCategoryAsync(existingCategory), Times.Once);
            _mockCache.Verify(x => x.RemoveAsync($"category_{categoryId}", default), Times.Once);
            _mockCache.Verify(x => x.RemoveAsync(It.IsAny<string>(), default), Times.AtLeastOnce);
        }

        [Fact]
        public async Task UpdateCategoryAsync_WithInvalidId_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var categoryId = 999;
            var updateCategoryDto = new UpdateCategoryDto
            {
                CategoryName = "Updated Category",
                Description = "Updated description"
            };

            _mockCategoryRepository.Setup(x => x.GetCategoryByIdAsync(categoryId))
                .ReturnsAsync((Category?)null);

            // Act & Assert
            await _categoryApplicationService.Invoking(x => x.UpdateCategoryAsync(categoryId, updateCategoryDto))
                .Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("Category not found");
        }

        [Fact]
        public async Task DeleteCategoryAsync_WithValidId_ShouldDeleteCategory()
        {
            // Arrange
            var categoryId = 1;

            _mockCategoryRepository.Setup(x => x.DeleteCategoryAsync(categoryId))
                .Returns(Task.CompletedTask);

            // Mock cache removal
            _mockCache.Setup(x => x.RemoveAsync(It.IsAny<string>(), default))
                .Returns(Task.CompletedTask);

            // Act
            await _categoryApplicationService.DeleteCategoryAsync(categoryId);

            // Assert
            _mockCategoryRepository.Verify(x => x.DeleteCategoryAsync(categoryId), Times.Once);
            _mockCache.Verify(x => x.RemoveAsync($"category_{categoryId}", default), Times.Once);
            _mockCache.Verify(x => x.RemoveAsync(It.IsAny<string>(), default), Times.AtLeastOnce);
        }
    }
}