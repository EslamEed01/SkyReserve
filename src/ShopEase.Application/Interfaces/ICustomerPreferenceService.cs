namespace ShopEase.Application.Interfaces
{
    public interface ICustomerPreferenceService
    {

        Task<string?> GetDefaultPaymentMethodIdAsync(int customerId);


    }
}
