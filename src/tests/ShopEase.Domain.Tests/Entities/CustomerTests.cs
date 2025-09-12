using FluentAssertions;
using ShopEase.Domain.Entities;
using Xunit;

namespace ShopEase.Domain.Tests.Entities
{
    public class CustomerTests
    {
        [Fact]
        public void Customer_ShouldInitializeWithDefaultValues()
        {
            // Act
            var customer = new Customer();

            // Assert
            customer.CustomerId.Should().Be(0);
            customer.FirstName.Should().BeNull();
            customer.LastName.Should().BeNull();
            customer.Address.Should().BeNull();
            customer.PhoneNumber.Should().BeNull();
            customer.UserId.Should().BeNull();
            customer.DefaultPaymentMethod.Should().BeNull();
            customer.DefaultShippingMethod.Should().BeNull();
            customer.Carts.Should().NotBeNull().And.BeEmpty();
        }

        [Fact]
        public void Customer_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var customer = new Customer();

            // Act
            customer.CustomerId = 1;
            customer.FirstName = "John";
            customer.LastName = "Doe";
            customer.Address = "123 Main Street";
            customer.PhoneNumber = "555-0123";
            customer.UserId = "user123";
            customer.DefaultPaymentMethod = "Stripe";
            customer.DefaultShippingMethod = "Standard";

            // Assert
            customer.CustomerId.Should().Be(1);
            customer.FirstName.Should().Be("John");
            customer.LastName.Should().Be("Doe");
            customer.Address.Should().Be("123 Main Street");
            customer.PhoneNumber.Should().Be("555-0123");
            customer.UserId.Should().Be("user123");
            customer.DefaultPaymentMethod.Should().Be("Stripe");
            customer.DefaultShippingMethod.Should().Be("Standard");
        }

        [Theory]
        [InlineData("Stripe")]
        [InlineData("CashOnDelivery")]
        [InlineData("PayPal")]
        public void Customer_DefaultPaymentMethod_ShouldAcceptValidValues(string paymentMethod)
        {
            // Arrange & Act
            var customer = new Customer { DefaultPaymentMethod = paymentMethod };

            // Assert
            customer.DefaultPaymentMethod.Should().Be(paymentMethod);
        }

        [Theory]
        [InlineData("Standard")]
        [InlineData("Express")]
        [InlineData("Overnight")]
        public void Customer_DefaultShippingMethod_ShouldAcceptValidValues(string shippingMethod)
        {
            // Arrange & Act
            var customer = new Customer { DefaultShippingMethod = shippingMethod };

            // Assert
            customer.DefaultShippingMethod.Should().Be(shippingMethod);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Customer_ShouldAllowNullOrEmptyOptionalFields(string? value)
        {
            // Arrange & Act
            var customer = new Customer
            {
                Address = value,
                DefaultPaymentMethod = value,
                DefaultShippingMethod = value
            };

            // Assert
            customer.Address.Should().Be(value);
            customer.DefaultPaymentMethod.Should().Be(value);
            customer.DefaultShippingMethod.Should().Be(value);
        }
    }
}