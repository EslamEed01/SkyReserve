using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ShopEase.Domain.Entities;
using ShopEase.Infrastructure.Data;
using ShopEase.Infrastructure.Repositories;
using Xunit;

namespace ShopEase.Infrastructure.Tests.Repositories
{
    public class ShipmentRepositoryTests : IDisposable
    {
        private readonly ShopEaseDbContext _context;
        private readonly ShipmentRepository _shipmentRepository;

        public ShipmentRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ShopEaseDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ShopEaseDbContext(options);
            _shipmentRepository = new ShipmentRepository(_context);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnShipmentWhenExists()
        {
            // Arrange
            var shipment = new Shipment
            {
                ShipmentId = 1,
                Address = "123 Test Street",
                City = "Test City",
                State = "Test State",
                Country = "Test Country",
                ZipCode = "12345"
            };

            await _context.Shipments.AddAsync(shipment);
            await _context.SaveChangesAsync();

            // Act
            var result = await _shipmentRepository.GetByIdAsync(1);

            // Assert
            result.Should().NotBeNull();
            result!.ShipmentId.Should().Be(1);
            result.Address.Should().Be("123 Test Street");
            result.City.Should().Be("Test City");
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNullWhenShipmentDoesNotExist()
        {
            // Act
            var result = await _shipmentRepository.GetByIdAsync(999);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllShipments()
        {
            // Arrange
            var shipments = new List<Shipment>
            {
                new() { Address = "Address 1", City = "City 1", State = "State 1", Country = "Country 1", ZipCode = "11111" },
                new() { Address = "Address 2", City = "City 2", State = "State 2", Country = "Country 2", ZipCode = "22222" },
                new() { Address = "Address 3", City = "City 3", State = "State 3", Country = "Country 3", ZipCode = "33333" }
            };

            await _context.Shipments.AddRangeAsync(shipments);
            await _context.SaveChangesAsync();

            // Act
            var result = await _shipmentRepository.GetAllAsync();

            // Assert
            result.Should().HaveCount(3);
            result.Select(s => s.City).Should().Contain(new[] { "City 1", "City 2", "City 3" });
        }

        [Fact]
        public async Task AddAsync_ShouldAddShipmentSuccessfully()
        {
            // Arrange
            var shipment = new Shipment
            {
                Address = "456 New Street",
                City = "New City",
                State = "New State",
                Country = "New Country",
                ZipCode = "54321"
            };

            // Act
            await _shipmentRepository.AddAsync(shipment);

            // Assert
            var savedShipment = await _context.Shipments
                .FirstOrDefaultAsync(s => s.Address == "456 New Street");

            savedShipment.Should().NotBeNull();
            savedShipment!.City.Should().Be("New City");
            savedShipment.State.Should().Be("New State");
            savedShipment.ZipCode.Should().Be("54321");
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateShipmentSuccessfully()
        {
            // Arrange
            var shipment = new Shipment
            {
                Address = "Original Address",
                City = "Original City",
                State = "Original State",
                Country = "Original Country",
                ZipCode = "00000"
            };

            await _context.Shipments.AddAsync(shipment);
            await _context.SaveChangesAsync();

            // Modify the shipment
            shipment.Address = "Updated Address";
            shipment.City = "Updated City";

            // Act
            await _shipmentRepository.UpdateAsync(shipment);

            // Assert
            var updatedShipment = await _context.Shipments.FindAsync(shipment.ShipmentId);
            updatedShipment.Should().NotBeNull();
            updatedShipment!.Address.Should().Be("Updated Address");
            updatedShipment.City.Should().Be("Updated City");
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteShipmentSuccessfully()
        {
            // Arrange
            var shipment = new Shipment
            {
                Address = "To Delete Address",
                City = "To Delete City",
                State = "To Delete State",
                Country = "To Delete Country",
                ZipCode = "99999"
            };

            await _context.Shipments.AddAsync(shipment);
            await _context.SaveChangesAsync();
            var shipmentId = shipment.ShipmentId;

            // Act
            await _shipmentRepository.DeleteAsync(shipmentId);

            // Assert
            var deletedShipment = await _context.Shipments.FindAsync(shipmentId);
            deletedShipment.Should().BeNull();
        }

        [Fact]
        public async Task DeleteAsync_ShouldNotThrowWhenShipmentDoesNotExist()
        {
            // Act & Assert
            var action = async () => await _shipmentRepository.DeleteAsync(999);
            await action.Should().NotThrowAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}