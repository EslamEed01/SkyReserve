using FluentAssertions;
using ShopEase.Domain.Entities;
using Xunit;

namespace ShopEase.Domain.Tests.Entities
{
    public class ShipmentTests
    {


        [Fact]
        public void Shipment_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var shipment = new Shipment();
            var shipmentDate = new DateTime(2023, 12, 1);

            // Act
            shipment.ShipmentId = 1;
            shipment.ShipmentDate = shipmentDate;
            shipment.Address = "123 Shipping Street";
            shipment.City = "Shipping City";
            shipment.State = "Shipping State";
            shipment.Country = "Egypt";
            shipment.ZipCode = "12345";

            // Assert
            shipment.ShipmentId.Should().Be(1);
            shipment.ShipmentDate.Should().Be(shipmentDate);
            shipment.Address.Should().Be("123 Shipping Street");
            shipment.City.Should().Be("Shipping City");
            shipment.State.Should().Be("Shipping State");
            shipment.Country.Should().Be("Egypt");
            shipment.ZipCode.Should().Be("12345");
        }

        [Theory]
        [InlineData("Egypt")]
        [InlineData("USA")]
        [InlineData("Canada")]
        public void Shipment_Country_ShouldAcceptValidCountries(string country)
        {
            // Arrange & Act
            var shipment = new Shipment { Country = country };

            // Assert
            shipment.Country.Should().Be(country);
        }

        [Theory]
        [InlineData("12345")]
        [InlineData("12345-6789")]
        [InlineData("AB1 2CD")]
        [InlineData(null)]
        public void Shipment_ZipCode_ShouldAcceptValidFormats(string? zipCode)
        {
            // Arrange & Act
            var shipment = new Shipment { ZipCode = zipCode };

            // Assert
            shipment.ZipCode.Should().Be(zipCode);
        }

        [Fact]
        public void Shipment_ShouldMaintainOrdersCollection()
        {
            // Arrange
            var shipment = new Shipment();
            var order1 = new Order { OrderId = 1 };
            var order2 = new Order { OrderId = 2 };

            // Act
            shipment.Orders.Add(order1);
            shipment.Orders.Add(order2);

            // Assert
            shipment.Orders.Should().HaveCount(2);
            shipment.Orders.Should().Contain(order1);
            shipment.Orders.Should().Contain(order2);
        }
    }
}