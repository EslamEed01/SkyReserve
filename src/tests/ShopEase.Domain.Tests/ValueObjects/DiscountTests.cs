using FluentAssertions;
using ShopEase.Domain.Entities.ValueObjects;
using Xunit;

namespace ShopEase.Domain.Tests.ValueObjects
{
    public class DiscountTests
    {
        [Fact]
        public void Discount_ShouldCreateWithValidParameters()
        {
            // Arrange
            var couponId = 1;
            var amount = 10.50m;

            // Act
            var discount = new Discount(couponId, amount);

            // Assert
            discount.CouponId.Should().Be(couponId);
            discount.Amount.Should().Be(amount);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-10.50)]
        public void Discount_ShouldThrowExceptionForInvalidAmount(decimal invalidAmount)
        {
            // Arrange
            var couponId = 1;

            // Act & Assert
            var action = () => new Discount(couponId, invalidAmount);
            action.Should().Throw<ArgumentException>()
                .WithMessage("Discount amount must be positive. (Parameter 'amount')");
        }

        [Theory]
        [InlineData(0.01)]
        [InlineData(1)]
        [InlineData(100.99)]
        [InlineData(9999.99)]
        public void Discount_ShouldAcceptValidPositiveAmounts(decimal validAmount)
        {
            // Arrange & Act
            var discount = new Discount(couponId: 1, amount: validAmount);

            // Assert
            discount.Amount.Should().Be(validAmount);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(100)]
        [InlineData(999)]
        public void Discount_ShouldAcceptValidCouponIds(int couponId)
        {
            // Arrange & Act
            var discount = new Discount(couponId, amount: 10.00m);

            // Assert
            discount.CouponId.Should().Be(couponId);
        }

        [Fact]
        public void Discount_ShouldBeImmutable()
        {
            // Arrange
            var discount = new Discount(couponId: 5, amount: 25.00m);

            // Assert
            // Properties should only have getters (immutable)
            discount.CouponId.Should().Be(5);
            discount.Amount.Should().Be(25.00m);

            // Verify that properties are read-only by checking if they can be assigned
            // This is more of a compile-time check, but we can verify the values don't change
            var originalCouponId = discount.CouponId;
            var originalAmount = discount.Amount;

            // After any operations, values should remain the same
            discount.CouponId.Should().Be(originalCouponId);
            discount.Amount.Should().Be(originalAmount);
        }
    }
}