using Microsoft.AspNetCore.Http;
using ShopEase.Application.Interfaces;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using System.Security.Claims;

namespace ShopEase.Application.Services
{
    public class CurrentCustomerService : ICurrentCustomerService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICurrentCustomerRepository _customerRepository;

        public CurrentCustomerService(IHttpContextAccessor httpContextAccessor, ICurrentCustomerRepository customerRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _customerRepository = customerRepository;
        }

        public async Task<Customer> GetCurrentCustomerAsync()
        {


            var user = _httpContextAccessor.HttpContext?.User;

            if (user == null)
                throw new UnauthorizedAccessException("User context not found.");

            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                      ?? user.FindFirst("sub")?.Value
                      ?? throw new UnauthorizedAccessException("User ID claim not found.");

            return await _customerRepository.GetByUserIdAsync(userId);




        }

        public async Task<int> GetCurrentCustomerIdAsync()
        {
            var customer = await GetCurrentCustomerAsync();
            if (customer == null)
                throw new Exception("Current customer not found.");
            return customer.CustomerId;


        }
    }

}
