using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using ShopEase.Application.DTOs.CartDTos;
using ShopEase.Application.Interfaces;
using ShopEase.Application.Services;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using Xunit;

namespace ShopEase.Application.Tests.Services
{
    public class CartApplicationServiceTests
    {
        private readonly Mock<ICartRepository> _mockCartRepository;
        private readonly Mock<IProductRepository> _mockProductRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ICurrentCustomerRepository> _mockCurrentCustomerRepository;
        private readonly Mock<ICustomerRepository> _mockCustomerRepository;
        private readonly Mock<ICurrentCustomerService> _mockCurrentCustomerService;
        private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly CartApplicationService _cartApplicationService;

        public CartApplicationServiceTests()
        {
            _mockCartRepository = new Mock<ICartRepository>();
            _mockProductRepository = new Mock<IProductRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockCurrentCustomerRepository = new Mock<ICurrentCustomerRepository>();
            _mockCustomerRepository = new Mock<ICustomerRepository>();
            _mockCurrentCustomerService = new Mock<ICurrentCustomerService>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockUserRepository = new Mock<IUserRepository>();

            _cartApplicationService = new CartApplicationService(
                _mockCartRepository.Object,
                _mockProductRepository.Object,
                _mockMapper.Object,
                _mockCurrentCustomerRepository.Object,
                _mockCustomerRepository.Object,
                _mockCurrentCustomerService.Object,
                _mockHttpContextAccessor.Object,
                _mockUserRepository.Object);
        }

        [Fact]
        public async Task AddToCartAsync_WithValidData_ShouldAddItemToCart()
        {
            // Arrange
            var userId = "user123";
            var addToCartDto = new AddToCartDto { ProductId = 1, Quantity = 2 };

            var user = new ApplicationUser
            {
                Id = userId,
                FirstName = "John",
                LastName = "Doe",
                PhoneNumber = "123-456-7890"
            };

            var customer = new Customer
            {
                CustomerId = 1,
                UserId = userId,
                FirstName = "John",
                LastName = "Doe"
            };

            var cart = new Cart
            {
                CartId = 1,
                CustomerId = 1,
                CartItems = new List<CartItem>()
            };

            var product = new Product
            {
                ProductId = 1,
                Name = "Test Product",
                Price = 10.00m,
                Stock = 100
            };

            var cartDto = new CartDto { CartId = 1, CustomerId = 1 };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);
            _mockCurrentCustomerRepository.Setup(x => x.GetByUserIdAsync(userId))
                .ReturnsAsync(customer);
            _mockCartRepository.Setup(x => x.GetCartByIdAsync(customer.CustomerId))
                .ReturnsAsync(cart);
            _mockProductRepository.Setup(x => x.GetProductByIdAsync(addToCartDto.ProductId))
                .ReturnsAsync(product);
            _mockCartRepository.Setup(x => x.AddItemToCartAsync(It.IsAny<CartItem>()))
                .ReturnsAsync(new CartItem());
            _mockMapper.Setup(x => x.Map<CartDto>(It.IsAny<Cart>()))
                .Returns(cartDto);

            // Act
            var result = await _cartApplicationService.AddToCartAsync(userId, addToCartDto);

            // Assert
            result.Should().NotBeNull();
            result.CartId.Should().Be(1);
            _mockCartRepository.Verify(x => x.AddItemToCartAsync(It.IsAny<CartItem>()), Times.Once);
        }

        [Fact]
        public async Task AddToCartAsync_WithZeroQuantity_ShouldThrowArgumentException()
        {
            // Arrange
            var userId = "user123";
            var addToCartDto = new AddToCartDto { ProductId = 1, Quantity = 0 };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _cartApplicationService.AddToCartAsync(userId, addToCartDto));
        }

        [Fact]
        public async Task AddToCartAsync_WithNegativeQuantity_ShouldThrowArgumentException()
        {
            // Arrange
            var userId = "user123";
            var addToCartDto = new AddToCartDto { ProductId = 1, Quantity = -1 };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _cartApplicationService.AddToCartAsync(userId, addToCartDto));
        }

        [Fact]
        public async Task AddToCartAsync_WithNonExistentProduct_ShouldThrowArgumentException()
        {
            // Arrange
            var userId = "user123";
            var addToCartDto = new AddToCartDto { ProductId = 999, Quantity = 1 };

            var user = new ApplicationUser { Id = userId };
            var customer = new Customer { CustomerId = 1, UserId = userId };
            var cart = new Cart { CartId = 1, CustomerId = 1, CartItems = new List<CartItem>() };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);
            _mockCurrentCustomerRepository.Setup(x => x.GetByUserIdAsync(userId))
                .ReturnsAsync(customer);
            _mockCartRepository.Setup(x => x.GetCartByIdAsync(customer.CustomerId))
                .ReturnsAsync(cart);
            _mockProductRepository.Setup(x => x.GetProductByIdAsync(addToCartDto.ProductId))
                .ReturnsAsync((Product?)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _cartApplicationService.AddToCartAsync(userId, addToCartDto));
        }

        [Fact]
        public async Task RemoveFromCartAsync_WithValidCartItem_ShouldReturnTrue()
        {
            // Arrange
            var customerId = 1;
            var cartItemId = 1;

            var cart = new Cart
            {
                CartId = 1,
                CustomerId = customerId,
                CartItems = new List<CartItem>
                {
                    new() { CartItemId = cartItemId, ProductId = 1, Quantity = 1 }
                }
            };

            _mockCartRepository.Setup(x => x.GetCartByIdAsync(customerId))
                .ReturnsAsync(cart);
            _mockCartRepository.Setup(x => x.RemoveCartItemAsync(cartItemId))
                .ReturnsAsync(true);

            // Act
            var result = await _cartApplicationService.RemoveFromCartAsync(customerId, cartItemId);

            // Assert
            result.Should().BeTrue();
            _mockCartRepository.Verify(x => x.RemoveCartItemAsync(cartItemId), Times.Once);
        }

        [Fact]
        public async Task RemoveFromCartAsync_WithNonExistentCart_ShouldReturnFalse()
        {
            // Arrange
            var customerId = 1;
            var cartItemId = 1;

            _mockCartRepository.Setup(x => x.GetCartByIdAsync(customerId))
                .ReturnsAsync((Cart?)null);

            // Act
            var result = await _cartApplicationService.RemoveFromCartAsync(customerId, cartItemId);

            // Assert
            result.Should().BeFalse();
            _mockCartRepository.Verify(x => x.RemoveCartItemAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task ClearCartAsync_WithValidCart_ShouldReturnTrue()
        {
            // Arrange
            var customerId = 1;
            var cart = new Cart { CartId = 1, CustomerId = customerId };

            _mockCartRepository.Setup(x => x.GetCartByIdAsync(customerId))
                .ReturnsAsync(cart);
            _mockCartRepository.Setup(x => x.ClearCartAsync(cart.CartId))
                .ReturnsAsync(true);

            // Act
            var result = await _cartApplicationService.ClearCartAsync(customerId);

            // Assert
            result.Should().BeTrue();
            _mockCartRepository.Verify(x => x.ClearCartAsync(cart.CartId), Times.Once);
        }

        [Fact]
        public async Task GetCartAsync_WithValidCustomerId_ShouldReturnCartDto()
        {
            // Arrange
            var customerId = 1;
            var cart = new Cart { CartId = 1, CustomerId = customerId };
            var cartDto = new CartDto { CartId = 1, CustomerId = customerId };

            _mockCartRepository.Setup(x => x.GetCartByIdAsync(customerId))
                .ReturnsAsync(cart);
            _mockMapper.Setup(x => x.Map<CartDto>(cart))
                .Returns(cartDto);

            // Act
            var result = await _cartApplicationService.GetCartAsync(customerId);

            // Assert
            result.Should().NotBeNull();
            result.CartId.Should().Be(1);
            result.CustomerId.Should().Be(customerId);
        }

        [Fact]
        public async Task GetCartAsync_WithNonExistentCart_ShouldThrowException()
        {
            // Arrange
            var customerId = 1;

            _mockCartRepository.Setup(x => x.GetCartByIdAsync(customerId))
                .ReturnsAsync((Cart?)null);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() =>
                _cartApplicationService.GetCartAsync(customerId));
        }
    }
}