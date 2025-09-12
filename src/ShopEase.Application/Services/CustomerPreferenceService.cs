using ShopEase.Application.Interfaces;
using ShopEase.Domain.Interfaces.Repositories;

namespace ShopEase.Application.Services
{
    public class CustomerPreferenceService : ICustomerPreferenceService
    {
        private readonly ICustomerPreferenceRepository _preferenceRepository;

        public CustomerPreferenceService(ICustomerPreferenceRepository preferenceRepository)
        {
            _preferenceRepository = preferenceRepository;
        }

        public async Task<string?> GetDefaultPaymentMethodIdAsync(int customerId)
        {
            return await _preferenceRepository.GetDefaultPaymentMethodIdAsync(customerId);
        }


    }
}
