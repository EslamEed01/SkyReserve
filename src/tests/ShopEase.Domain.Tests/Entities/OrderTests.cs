using FluentAssertions;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Entities.ValueObjects;
using Xunit;

namespace ShopEase.Domain.Tests.Entities
{
    public class OrderTests
    {
        [Fact]
        public void Order_ShouldInitializeWithDefaultValues()
        {
            // Act
            var order = new Order();

            // Assert
            order.OrderId.Should().Be(0);
            order.OrderDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            order.TotalPrice.Should().Be(0);
            order.CustomerId.Should().Be(0);
            order.PaymentId.Should().BeNull();
            order.ShipmentId.Should().Be(0);
            order.CouponId.Should().BeNull();
            order.StatusId.Should().Be(1);
            order.PaymentMethod.Should().Be("stripe");
            order.ShippingMethod.Should().Be("delivery");
            order.OrderItems.Should().NotBeNull().And.BeEmpty();
            order.HasDiscount.Should().BeFalse();
        }

        [Fact]
        public void Order_GetTotalAfterDiscount_ShouldReturnCorrectAmountWithoutDiscount()
        {
            // Arrange
            var order = new Order();
            order.OrderItems.Add(new OrderItem { Price = 10.00m, Quantity = 2 });
            order.OrderItems.Add(new OrderItem { Price = 15.00m, Quantity = 1 });

            // Act
            var total = order.GetTotalAfterDiscount();

            // Assert
            total.Should().Be(35.00m); // (10 * 2) + (15 * 1) = 35
        }

        [Fact]
        public void Order_GetTotalAfterDiscount_ShouldReturnCorrectAmountWithDiscount()
        {
            // Arrange
            var order = new Order();
            order.OrderItems.Add(new OrderItem { Price = 10.00m, Quantity = 2 });
            order.OrderItems.Add(new OrderItem { Price = 15.00m, Quantity = 1 });

            var discount = new Discount(1, 5.00m);
            order.ApplyDiscount(discount);

            // Act
            var total = order.GetTotalAfterDiscount();

            // Assert
            total.Should().Be(30.00m); // 35 - 5 = 30
        }

        [Fact]
        public void Order_ApplyDiscount_ShouldApplyDiscountSuccessfully()
        {
            // Arrange
            var order = new Order();
            var discount = new Discount(couponId: 1, amount: 10.00m);

            // Act
            order.ApplyDiscount(discount);

            // Assert
            order.HasDiscount.Should().BeTrue();
            order.DiscountValue.Should().Be(10.00m);
            order.AppliedCouponId.Should().Be(1);
        }

        [Fact]
        public void Order_ApplyDiscount_ShouldThrowExceptionWhenDiscountAlreadyApplied()
        {
            // Arrange
            var order = new Order();
            var discount1 = new Discount(couponId: 1, amount: 10.00m);
            var discount2 = new Discount(couponId: 2, amount: 5.00m);

            order.ApplyDiscount(discount1);

            // Act & Assert
            var action = () => order.ApplyDiscount(discount2);
            action.Should().Throw<InvalidOperationException>()
                .WithMessage("Discount already applied to this order.");
        }



        [Fact]
        public void Order_HasDiscount_ShouldReturnFalseInitially()
        {
            // Arrange & Act
            var order = new Order();

            // Assert
            order.HasDiscount.Should().BeFalse();
        }

        [Fact]
        public void Order_HasDiscount_ShouldReturnTrueAfterApplyingDiscount()
        {
            // Arrange
            var order = new Order();
            var discount = new Discount(couponId: 1, amount: 5.00m);

            // Act
            order.ApplyDiscount(discount);

            // Assert
            order.HasDiscount.Should().BeTrue();
        }

        [Theory]
        [InlineData("stripe")]
        [InlineData("paypal")]
        [InlineData("cash")]
        public void Order_PaymentMethod_ShouldAcceptValidValues(string paymentMethod)
        {
            // Arrange & Act
            var order = new Order { PaymentMethod = paymentMethod };

            // Assert
            order.PaymentMethod.Should().Be(paymentMethod);
        }

        [Theory]
        [InlineData("delivery")]
        [InlineData("pickup")]
        [InlineData("express")]
        public void Order_ShippingMethod_ShouldAcceptValidValues(string shippingMethod)
        {
            // Arrange & Act
            var order = new Order { ShippingMethod = shippingMethod };

            // Assert
            order.ShippingMethod.Should().Be(shippingMethod);
        }
    }
}