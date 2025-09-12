using ShopEase.Application.DTOs.CartDTos;

namespace ShopEase.Application.Interfaces
{
    public interface ICartApplicationService
    {
        Task<CartDto> GetCartAsync(int customerId);
        Task<CartDto> AddToCartAsync(string userId, AddToCartDto addToCartDto);
        Task<CartDto> UpdateCartItemAsync(int customerId, int cartItemId, UpdateCartItemDto updateDto);
        Task<bool> RemoveFromCartAsync(int customerId, int cartItemId);
        Task<bool> ClearCartAsync(int customerId);


    }
}
