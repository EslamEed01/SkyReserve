using ShopEase.Domain.Entities;

namespace ShopEase.Domain.Interfaces.Repositories
{
    public interface ICartRepository
    {

        Task<Cart?> GetCartByIdAsync(int customerId);
        Task<Cart?> CreatCartAsync(int customerId);
        Task<CartItem> AddItemToCartAsync(CartItem cartItem);

        Task<CartItem> UpdateCartItemAsync(int cartItemId, int quantity);
        Task<bool> RemoveCartItemAsync(int cartItemId);
        Task<bool> ClearCartAsync(int cartId);
        Task<CartItem> GetCartItemAsync(int cartId, int productId);



    }
}
