using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;
using ShopEase.Infrastructure.Repositories;
using Xunit;

namespace ShopEase.Infrastructure.Tests.Repositories
{
    public class CartRepositoryTests : IDisposable
    {
        private readonly ShopEaseDbContext _context;
        private readonly CartRepository _cartRepository;
        private readonly Mock<ICurrentCustomerRepository> _mockCurrentCustomerRepository;

        public CartRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ShopEaseDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ShopEaseDbContext(options);
            _mockCurrentCustomerRepository = new Mock<ICurrentCustomerRepository>();
            _cartRepository = new CartRepository(_context, _mockCurrentCustomerRepository.Object);
        }

        [Fact]
        public async Task AddItemToCartAsync_ShouldAddCartItemSuccessfully()
        {
            // Arrange
            var cartItem = new CartItem
            {
                CartId = 1,
                ProductId = 1,
                Quantity = 2,
                Price = 10.00m // Added required Price property
            };

            // Act
            var result = await _cartRepository.AddItemToCartAsync(cartItem);

            // Assert
            result.Should().NotBeNull();
            result.CartId.Should().Be(1);
            result.ProductId.Should().Be(1);
            result.Quantity.Should().Be(2);

            var savedItem = await _context.CartItems.FindAsync(result.CartItemId);
            savedItem.Should().NotBeNull();
        }

        [Fact]
        public async Task GetCartByIdAsync_ShouldReturnCartWithItems()
        {
            // Arrange
            var user = new ApplicationUser
            {
                Id = "user1",
                Email = "test@test.com",
                FirstName = "Test",
                LastName = "User"
            };
            var customer = new Customer
            {
                CustomerId = 1,
                UserId = "user1",
                FirstName = "Test",
                LastName = "User",
                PhoneNumber = "1234567890",
                User = user
            };
            var cart = new Cart { CartId = 1, CustomerId = 1, Customer = customer };
            var cartItem = new CartItem
            {
                CartId = 1,
                ProductId = 1,
                Quantity = 2,
                Price = 10.00m // Added required Price property
            };

            await _context.Users.AddAsync(user);
            await _context.Customers.AddAsync(customer);
            await _context.Carts.AddAsync(cart);
            await _context.CartItems.AddAsync(cartItem);
            await _context.SaveChangesAsync();

            // Act
            var result = await _cartRepository.GetCartByIdAsync(1);

            // Assert
            result.Should().NotBeNull();
            result!.CustomerId.Should().Be(1);
            result.CartItems.Should().HaveCount(1);
            result.Customer.Should().NotBeNull();
        }

        [Fact]
        public async Task ClearCartAsync_ShouldRemoveAllCartItems()
        {
            // Arrange
            var cart = new Cart { CartId = 1, CustomerId = 1 };
            var cartItem1 = new CartItem
            {
                CartId = 1,
                ProductId = 1,
                Quantity = 2,
                Price = 10.00m // Added required Price property
            };
            var cartItem2 = new CartItem
            {
                CartId = 1,
                ProductId = 2,
                Quantity = 1,
                Price = 15.00m // Added required Price property
            };

            await _context.Carts.AddAsync(cart);
            await _context.CartItems.AddRangeAsync(cartItem1, cartItem2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _cartRepository.ClearCartAsync(1);

            // Assert
            result.Should().BeTrue();
            var remainingItems = await _context.CartItems.Where(ci => ci.CartId == 1).ToListAsync();
            remainingItems.Should().BeEmpty();
        }

        [Fact]
        public async Task CreatCartAsync_ShouldCreateNewCart()
        {
            // Arrange
            var customerId = 1;

            // Act
            var result = await _cartRepository.CreatCartAsync(customerId);

            // Assert
            result.Should().NotBeNull();
            result!.CustomerId.Should().Be(customerId);
            result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
            result.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

            var savedCart = await _context.Carts.FindAsync(result.CartId);
            savedCart.Should().NotBeNull();
        }

        [Fact]
        public async Task GetCartItemAsync_ShouldReturnCorrectCartItem()
        {
            // Arrange
            var cartItem = new CartItem
            {
                CartId = 1,
                ProductId = 1,
                Quantity = 2,
                Price = 10.00m // Added required Price property
            };
            await _context.CartItems.AddAsync(cartItem);
            await _context.SaveChangesAsync();

            // Act
            var result = await _cartRepository.GetCartItemAsync(1, 1);

            // Assert
            result.Should().NotBeNull();
            result.CartId.Should().Be(1);
            result.ProductId.Should().Be(1);
            result.Quantity.Should().Be(2);
        }

        [Fact]
        public async Task RemoveCartItemAsync_ShouldRemoveCartItemSuccessfully()
        {
            // Arrange
            var cart = new Cart { CartId = 1, CustomerId = 1 };
            var cartItem = new CartItem { CartItemId = 1, CartId = 1, ProductId = 1, Quantity = 2, Cart = cart };

            await _context.Carts.AddAsync(cart);
            await _context.CartItems.AddAsync(cartItem);
            await _context.SaveChangesAsync();

            // Act
            var result = await _cartRepository.RemoveCartItemAsync(1);

            // Assert
            result.Should().BeTrue();
            var removedItem = await _context.CartItems.FindAsync(1);
            removedItem.Should().BeNull();
        }

        [Fact]
        public async Task RemoveCartItemAsync_ShouldReturnFalseForNonExistentItem()
        {
            // Act
            var result = await _cartRepository.RemoveCartItemAsync(999);

            // Assert
            result.Should().BeFalse();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}