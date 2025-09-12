using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ShopEase.Domain.Entities;
using ShopEase.Infrastructure.Data;
using ShopEase.Infrastructure.Repositories;
using Xunit;

namespace ShopEase.Infrastructure.Tests.Repositories
{
    public class CustomerRepositoryTests : IDisposable
    {
        private readonly ShopEaseDbContext _context;
        private readonly CustomerRepository _customerRepository;

        public CustomerRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ShopEaseDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ShopEaseDbContext(options);
            _customerRepository = new CustomerRepository(_context);
        }

        [Fact]
        public async Task AddCustomerAsync_ShouldAddCustomerSuccessfully()
        {
            // Arrange
            var customer = new Customer
            {
                FirstName = "John",
                LastName = "Doe",
                PhoneNumber = "123-456-7890",
                Address = "123 Main St",
                UserId = "user123"
            };

            // Act
            var result = await _customerRepository.AddCustomerAsync(customer);

            // Assert
            result.Should().NotBeNull();
            result.FirstName.Should().Be("John");
            result.LastName.Should().Be("Doe");
            result.PhoneNumber.Should().Be("123-456-7890");
            result.Address.Should().Be("123 Main St");
            result.UserId.Should().Be("user123");
            result.CustomerId.Should().BeGreaterThan(0);

            // Verify it's actually saved in the database
            var savedCustomer = await _context.Customers.FindAsync(result.CustomerId);
            savedCustomer.Should().NotBeNull();
            savedCustomer!.FirstName.Should().Be("John");
            savedCustomer.LastName.Should().Be("Doe");
        }

        [Fact]
        public async Task AddCustomerAsync_ShouldGenerateUniqueCustomerId()
        {
            // Arrange
            var customer1 = new Customer
            {
                FirstName = "Customer",
                LastName = "One",
                PhoneNumber = "111-111-1111",
                UserId = "user1"
            };

            var customer2 = new Customer
            {
                FirstName = "Customer",
                LastName = "Two",
                PhoneNumber = "222-222-2222",
                UserId = "user2"
            };

            // Act
            var result1 = await _customerRepository.AddCustomerAsync(customer1);
            var result2 = await _customerRepository.AddCustomerAsync(customer2);

            // Assert
            result1.CustomerId.Should().NotBe(result2.CustomerId);
            result1.CustomerId.Should().BeGreaterThan(0);
            result2.CustomerId.Should().BeGreaterThan(0);
        }

        [Theory]
        [InlineData("John", "Doe", "123-456-7890")]
        [InlineData("Jane", "Smith", "987-654-3210")]
        [InlineData("Bob", "Wilson", "555-123-4567")]
        public async Task AddCustomerAsync_ShouldHandleMultipleCustomers(string firstName, string lastName, string phoneNumber)
        {
            // Arrange
            var customer = new Customer
            {
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                UserId = $"user_{firstName.ToLower()}"
            };

            // Act
            var result = await _customerRepository.AddCustomerAsync(customer);

            // Assert
            result.Should().NotBeNull();
            result.FirstName.Should().Be(firstName);
            result.LastName.Should().Be(lastName);
            result.PhoneNumber.Should().Be(phoneNumber);
        }

        [Fact]
        public async Task AddCustomerAsync_ShouldHandleOptionalProperties()
        {
            // Arrange
            var customer = new Customer
            {
                FirstName = "Test",
                LastName = "User",
                PhoneNumber = "123-456-7890",
                UserId = "testuser",
                Address = null, // Optional property
                DefaultPaymentMethod = "Stripe",
                DefaultShippingMethod = "Standard"
            };

            // Act
            var result = await _customerRepository.AddCustomerAsync(customer);

            // Assert
            result.Should().NotBeNull();
            result.Address.Should().BeNull();
            result.DefaultPaymentMethod.Should().Be("Stripe");
            result.DefaultShippingMethod.Should().Be("Standard");
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}