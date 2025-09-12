using Microsoft.EntityFrameworkCore;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;

namespace ShopEase.Infrastructure.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly ShopEaseDbContext _easeDbContext;
        private readonly ICurrentCustomerRepository _currentCustomerRepository;

        public CartRepository(ShopEaseDbContext easeDbContext, ICurrentCustomerRepository currentCustomerRepository)
        {
            _easeDbContext = easeDbContext;
            _currentCustomerRepository = currentCustomerRepository;
        }

        public async Task<CartItem> AddItemToCartAsync(CartItem cartItem)
        {
            await _easeDbContext.CartItems.AddAsync(cartItem);
            await _easeDbContext.SaveChangesAsync();
            return cartItem;
        }

        public async Task<bool> ClearCartAsync(int cartId)
        {
            var cartItem = await _easeDbContext.CartItems
                .Where(ci => ci.CartId == cartId)
                .ToListAsync();

            if (cartItem.Any())
            {
                _easeDbContext.CartItems.RemoveRange(cartItem);
                var cart = await _easeDbContext.Carts.FindAsync(cartId);
                if (cart is not null)
                {
                    cart.UpdatedAt = DateTime.UtcNow;
                }
                await _easeDbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<Cart?> CreatCartAsync(int customerId)
        {
            var cart = new Cart
            {
                CustomerId = customerId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _easeDbContext.Carts.Add(cart);
            await _easeDbContext.SaveChangesAsync();
            return cart;
        }

        public async Task<Cart?> GetCartByIdAsync(int customerId)
        {
            var cart = await _easeDbContext.Carts
                .AsNoTracking()
                .Where(c => c.CustomerId == customerId)
                .Select(c => new Cart
                {
                    CartId = c.CartId,
                    CustomerId = c.CustomerId,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    Customer = new Customer
                    {
                        CustomerId = c.Customer.CustomerId,
                        FirstName = c.Customer.FirstName,
                        LastName = c.Customer.LastName
                    }
                })
                .FirstOrDefaultAsync();

            if (cart == null) return null;

            var cartItems = await _easeDbContext.CartItems
                .AsNoTracking()
                .Where(ci => ci.CartId == cart.CartId)
                .Select(ci => new CartItem
                {
                    CartItemId = ci.CartItemId,
                    CartId = ci.CartId,
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    Price = ci.Price,
                    Product = new Product
                    {
                        ProductId = ci.Product.ProductId,
                        Name = ci.Product.Name,
                        Price = ci.Product.Price,
                        Stock = ci.Product.Stock,
                        ImageUrl = ci.Product.ImageUrl
                    }
                })
                .ToListAsync();

            cart.CartItems = cartItems;
            return cart;
        }

        public Task<CartItem> GetCartItemAsync(int cartId, int productId)
        {
            var cartItem = _easeDbContext.CartItems
                .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.ProductId == productId);

            return cartItem!;
        }

        public async Task<bool> RemoveCartItemAsync(int cartItemId)
        {
            using var transaction = await _easeDbContext.Database.BeginTransactionAsync();
            try
            {
                var cartIdQuery = _easeDbContext.CartItems
                    .Where(ci => ci.CartItemId == cartItemId)
                    .Select(ci => ci.CartId);

                var cartId = await cartIdQuery.FirstOrDefaultAsync();
                if (cartId == 0)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                var deletedCount = await _easeDbContext.CartItems
                    .Where(ci => ci.CartItemId == cartItemId)
                    .ExecuteDeleteAsync();

                if (deletedCount > 0)
                {
                    await _easeDbContext.Carts
                        .Where(c => c.CartId == cartId)
                        .ExecuteUpdateAsync(c => c.SetProperty(cart => cart.UpdatedAt, DateTime.UtcNow));
                }

                await transaction.CommitAsync();
                return deletedCount > 0;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<CartItem> UpdateCartItemAsync(int cartItemId, int quantity)
        {
            var cartItem = await _easeDbContext.CartItems
               .Include(ci => ci.Cart)
               .Include(ci => ci.Product)
               .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId);

            if (cartItem != null)
            {
                cartItem.Quantity = quantity;
                cartItem.Price = cartItem.Product.Price;
                cartItem.Cart.UpdatedAt = DateTime.UtcNow;
                await _easeDbContext.SaveChangesAsync();
            }

            return cartItem!;
        }
    }
}
