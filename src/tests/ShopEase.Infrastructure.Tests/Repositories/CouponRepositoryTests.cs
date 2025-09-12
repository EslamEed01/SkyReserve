using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ShopEase.Domain.Entities;
using ShopEase.Infrastructure.Data;
using ShopEase.Infrastructure.Repositories;
using Xunit;

namespace ShopEase.Infrastructure.Tests.Repositories
{
    public class CouponRepositoryTests : IDisposable
    {
        private readonly ShopEaseDbContext _context;
        private readonly CouponRepository _couponRepository;

        public CouponRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ShopEaseDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ShopEaseDbContext(options);
            _couponRepository = new CouponRepository(_context);
        }

        [Fact]
        public async Task ExistsAsync_ShouldReturnTrueForValidActiveCoupon()
        {
            // Arrange
            var coupon = new Coupon
            {
                Code = "VALID20",
                Description = "Valid coupon for testing", // Added required Description
                IsActive = true,
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(1),
                DiscountAmount = 20,
                DiscountType = "Percentage",
                MinOrderAmount = 0 // Added required MinOrderAmount
            };

            await _context.Coupons.AddAsync(coupon);
            await _context.SaveChangesAsync();

            // Act
            var result = await _couponRepository.ExistsAsync("VALID20");

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task ExistsAsync_ShouldReturnFalseForExpiredCoupon()
        {
            // Arrange
            var coupon = new Coupon
            {
                Code = "EXPIRED20",
                Description = "Expired coupon for testing", // Added required Description
                IsActive = true,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(-1),
                DiscountAmount = 20,
                DiscountType = "Percentage",
                MinOrderAmount = 0 // Added required MinOrderAmount
            };

            await _context.Coupons.AddAsync(coupon);
            await _context.SaveChangesAsync();

            // Act
            var result = await _couponRepository.ExistsAsync("EXPIRED20");

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task ExistsAsync_ShouldReturnFalseForInactiveCoupon()
        {
            // Arrange
            var coupon = new Coupon
            {
                Code = "INACTIVE20",
                Description = "Inactive coupon for testing", // Added required Description
                IsActive = false,
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(1),
                DiscountAmount = 20,
                DiscountType = "Percentage",
                MinOrderAmount = 0 // Added required MinOrderAmount
            };

            await _context.Coupons.AddAsync(coupon);
            await _context.SaveChangesAsync();

            // Act
            var result = await _couponRepository.ExistsAsync("INACTIVE20");

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task GetByCodeAsync_ShouldReturnCouponWhenExists()
        {
            // Arrange
            var coupon = new Coupon
            {
                Code = "TEST20",
                Description = "Test coupon for testing", // Added required Description
                IsActive = true,
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(1),
                DiscountAmount = 20,
                DiscountType = "Percentage",
                MinOrderAmount = 100
            };

            await _context.Coupons.AddAsync(coupon);
            await _context.SaveChangesAsync();

            // Act
            var result = await _couponRepository.GetByCodeAsync("TEST20");

            // Assert
            result.Should().NotBeNull();
            result!.Code.Should().Be("TEST20");
            result.DiscountAmount.Should().Be(20);
            result.DiscountType.Should().Be("Percentage");
            result.MinOrderAmount.Should().Be(100);
        }

        [Fact]
        public async Task GetByCodeAsync_ShouldReturnNullWhenCouponDoesNotExist()
        {
            // Act
            var result = await _couponRepository.GetByCodeAsync("NONEXISTENT");

            // Assert
            result.Should().BeNull();
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public async Task GetByCodeAsync_ShouldReturnNullForInvalidCodes(string? code)
        {
            // Act
            var result = await _couponRepository.GetByCodeAsync(code!);

            // Assert
            result.Should().BeNull();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}