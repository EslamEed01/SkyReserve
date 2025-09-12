using FluentAssertions;
using ShopEase.Domain.Entities;
using Xunit;

namespace ShopEase.Domain.Tests.Entities
{
    public class CartTests
    {
        [Fact]
        public void Cart_ShouldInitializeWithDefaultValues()
        {
            // Act
            var cart = new Cart();

            // Assert
            cart.CartId.Should().Be(0);
            cart.CustomerId.Should().Be(0);
            cart.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            cart.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            cart.CartItems.Should().NotBeNull().And.BeEmpty();
        }

        [Fact]
        public void Cart_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var cart = new Cart();
            var createdDate = new DateTime(2023, 1, 1);
            var updatedDate = new DateTime(2023, 1, 2);

            // Act
            cart.CartId = 1;
            cart.CustomerId = 100;
            cart.CreatedAt = createdDate;
            cart.UpdatedAt = updatedDate;

            // Assert
            cart.CartId.Should().Be(1);
            cart.CustomerId.Should().Be(100);
            cart.CreatedAt.Should().Be(createdDate);
            cart.UpdatedAt.Should().Be(updatedDate);
        }

        [Fact]
        public void Cart_ShouldMaintainCartItemsCollection()
        {
            // Arrange
            var cart = new Cart();
            var cartItem1 = new CartItem { CartItemId = 1, ProductId = 1, Quantity = 2, Price = 10.00m };
            var cartItem2 = new CartItem { CartItemId = 2, ProductId = 2, Quantity = 1, Price = 15.00m };

            // Act
            cart.CartItems.Add(cartItem1);
            cart.CartItems.Add(cartItem2);

            // Assert
            cart.CartItems.Should().HaveCount(2);
            cart.CartItems.Should().Contain(cartItem1);
            cart.CartItems.Should().Contain(cartItem2);
        }
    }
}