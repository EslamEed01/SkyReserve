using FluentAssertions;
using ShopEase.Domain.Entities;
using Xunit;

namespace ShopEase.Domain.Tests.Entities
{
    public class ProductTests
    {
        [Fact]
        public void Product_ShouldInitializeWithDefaultValues()
        {
            // Act
            var product = new Product();

            // Assert
            product.ProductId.Should().Be(0);
            product.Name.Should().BeNull();
            product.SKU.Should().BeNull();
            product.Description.Should().BeNull();
            product.Price.Should().Be(0);
            product.Stock.Should().Be(0);
            product.ImageUrl.Should().BeNull();
            product.CategoryId.Should().Be(0);
            product.CartItems.Should().NotBeNull().And.BeEmpty();
            product.Wishlists.Should().NotBeNull().And.BeEmpty();
            product.OrderItems.Should().NotBeNull().And.BeEmpty();
            product.Reviews.Should().NotBeNull().And.BeEmpty();
        }

        [Fact]
        public void Product_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var product = new Product();

            // Act
            product.ProductId = 1;
            product.Name = "Test Product";
            product.SKU = "TEST-001";
            product.Description = "Test Description";
            product.Price = 99.99m;
            product.Stock = 10;
            product.ImageUrl = "https://example.com/image.jpg";
            product.CategoryId = 5;

            // Assert
            product.ProductId.Should().Be(1);
            product.Name.Should().Be("Test Product");
            product.SKU.Should().Be("TEST-001");
            product.Description.Should().Be("Test Description");
            product.Price.Should().Be(99.99m);
            product.Stock.Should().Be(10);
            product.ImageUrl.Should().Be("https://example.com/image.jpg");
            product.CategoryId.Should().Be(5);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public void Product_ShouldAllowZeroOrNegativeStock(int stockValue)
        {
            // Arrange & Act
            var product = new Product { Stock = stockValue };

            // Assert
            product.Stock.Should().Be(stockValue);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(0.01)]
        [InlineData(999999.99)]
        public void Product_ShouldAllowValidPrices(decimal price)
        {
            // Arrange & Act
            var product = new Product { Price = price };

            // Assert
            product.Price.Should().Be(price);
        }
    }
}