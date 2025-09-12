using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Moq;
using ShopEase.Application.DTOs.ProductDTos;
using ShopEase.Application.Interfaces;
using ShopEase.Application.Services;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using Xunit;

namespace ShopEase.Application.Tests.Services
{
    public class ProductApplicationServiceTests
    {
        private readonly Mock<IProductRepository> _mockProductRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IImageUploader> _mockImageUploader;
        private readonly Mock<IDistributedCache> _mockCache;
        private readonly Mock<ILogger<ProductApplicationService>> _mockLogger;
        private readonly ProductApplicationService _productApplicationService;

        public ProductApplicationServiceTests()
        {
            _mockProductRepository = new Mock<IProductRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockImageUploader = new Mock<IImageUploader>();
            _mockCache = new Mock<IDistributedCache>();
            _mockLogger = new Mock<ILogger<ProductApplicationService>>();

            _productApplicationService = new ProductApplicationService(
                _mockProductRepository.Object,
                _mockMapper.Object,
                _mockImageUploader.Object,
                _mockCache.Object,
                _mockLogger.Object);
        }





        [Fact]
        public async Task AddProductAsync_WithValidData_ShouldAddProduct()
        {
            // Arrange
            var createProductDto = new CreateProductDto
            {
                Name = "New Product",
                Price = 29.99m,
                Description = "Test Description"
            };
            var product = new Product { Name = "New Product", Price = 29.99m };

            _mockMapper.Setup(x => x.Map<Product>(createProductDto))
                .Returns(product);
            _mockProductRepository.Setup(x => x.AddProductAsync(It.IsAny<Product>()))
                .Returns(Task.CompletedTask);

            // Act
            await _productApplicationService.AddProductAsync(createProductDto);

            // Assert
            _mockProductRepository.Verify(x => x.AddProductAsync(It.Is<Product>(p => p.Name == "New Product")), Times.Once);
        }

        [Fact]
        public async Task UpdateProductAsync_WithValidData_ShouldUpdateProduct()
        {
            // Arrange
            var productId = 1;
            var updateProductDto = new UpdateProductDto
            {
                Name = "Updated Product",
                Price = 39.99m
            };
            var existingProduct = new Product { ProductId = productId, Name = "Old Product", Price = 29.99m };

            _mockProductRepository.Setup(x => x.GetProductByIdAsync(productId))
                .ReturnsAsync(existingProduct);
            _mockMapper.Setup(x => x.Map(updateProductDto, existingProduct));
            _mockProductRepository.Setup(x => x.UpdateProductAsync(existingProduct))
                .Returns(Task.CompletedTask);

            // Act
            await _productApplicationService.UpdateProductAsync(productId, updateProductDto);

            // Assert
            _mockProductRepository.Verify(x => x.UpdateProductAsync(existingProduct), Times.Once);
            _mockCache.Verify(x => x.RemoveAsync($"product_{productId}", default), Times.Once);
        }

        [Fact]
        public async Task UpdateProductAsync_WithNonExistentProduct_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var productId = 999;
            var updateProductDto = new UpdateProductDto { Name = "Updated Product" };

            _mockProductRepository.Setup(x => x.GetProductByIdAsync(productId))
                .ReturnsAsync((Product?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _productApplicationService.UpdateProductAsync(productId, updateProductDto));
        }

        [Fact]
        public async Task DeleteProductAsync_WithValidId_ShouldDeleteProduct()
        {
            // Arrange
            var productId = 1;

            _mockProductRepository.Setup(x => x.DeleteProductAsync(productId))
                .Returns(Task.CompletedTask);

            // Act
            await _productApplicationService.DeleteProductAsync(productId);

            // Assert
            _mockProductRepository.Verify(x => x.DeleteProductAsync(productId), Times.Once);
            _mockCache.Verify(x => x.RemoveAsync($"product_{productId}", default), Times.Once);
        }
    }
}