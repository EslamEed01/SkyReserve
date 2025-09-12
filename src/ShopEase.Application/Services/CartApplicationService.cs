using AutoMapper;
using Microsoft.AspNetCore.Http;
using ShopEase.Application.DTOs.CartDTos;
using ShopEase.Application.Interfaces;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Interfaces.Repositories;

namespace ShopEase.Application.Services
{
    public class CartApplicationService : ICartApplicationService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentCustomerRepository _currentCustomerRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ICurrentCustomerService _currentCustomerService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;

        public CartApplicationService(ICartRepository cartRepository, IProductRepository productRepository, IMapper mapper, ICurrentCustomerRepository currentCustomerRepository, ICustomerRepository customerRepository
            , ICurrentCustomerService currentCustomerService, IHttpContextAccessor httpContextAccessor, IUserRepository userRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
            _mapper = mapper;
            _currentCustomerRepository = currentCustomerRepository;
            _customerRepository = customerRepository;
            _currentCustomerService = currentCustomerService;
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
        }

        public async Task<CartDto> AddToCartAsync(string userId, AddToCartDto addToCartDto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            var CusUser = await _currentCustomerRepository.GetByUserIdAsync(userId);

            if (addToCartDto.Quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }

            if (CusUser == null)
            {
                var customer = new Domain.Entities.Customer
                {
                    UserId = user.Id,
                    FirstName = user.FirstName ?? "",
                    LastName = user.LastName ?? "",
                    PhoneNumber = user.PhoneNumber ?? "",
                };
                await _customerRepository.AddCustomerAsync(customer);
                await _cartRepository.CreatCartAsync(customer.CustomerId);
                CusUser = customer;
            }

            var cart = await _cartRepository.GetCartByIdAsync(CusUser.CustomerId);
            if (cart == null)
            {
                await _cartRepository.CreatCartAsync(CusUser.CustomerId);
                cart = await _cartRepository.GetCartByIdAsync(CusUser.CustomerId);
            }

            var product = await _productRepository.GetProductByIdAsync(addToCartDto.ProductId);
            if (product == null)
            {
                throw new ArgumentException("Product not found");
            }

            if (product.Stock < addToCartDto.Quantity)
            {
                throw new ArgumentException($"Insufficient stock. Available: {product.Stock}, Requested: {addToCartDto.Quantity}");
            }

            var existingCartItem = cart.CartItems?.FirstOrDefault(ci => ci.ProductId == addToCartDto.ProductId);

            if (existingCartItem != null)
            {
                var newQuantity = existingCartItem.Quantity + addToCartDto.Quantity;

                if (product.Stock < newQuantity)
                {
                    throw new ArgumentException($"Insufficient stock. Available: {product.Stock}, Total requested: {newQuantity}");
                }

                existingCartItem.Quantity = newQuantity;
                existingCartItem.Price = product.Price;
                await _cartRepository.UpdateCartItemAsync(existingCartItem.CartItemId, existingCartItem.Quantity);
            }
            else
            {
                var newCartItem = new CartItem
                {
                    ProductId = addToCartDto.ProductId,
                    Quantity = addToCartDto.Quantity,
                    Price = product.Price,
                    CartId = cart.CartId
                };
                await _cartRepository.AddItemToCartAsync(newCartItem);
            }

            cart = await _cartRepository.GetCartByIdAsync(CusUser.CustomerId);
            return _mapper.Map<CartDto>(cart);
        }

        public async Task<bool> ClearCartAsync(int customerId)
        {
            var cart = await _cartRepository.GetCartByIdAsync(customerId);
            if (cart == null)
            {
                return false;
            }

            return await _cartRepository.ClearCartAsync(cart.CartId);
        }

        public async Task<CartDto> GetCartAsync(int customerId)
        {
            var cart = await _cartRepository.GetCartByIdAsync(customerId);
            if (cart == null)
            {
                throw new Exception("Cart not found");
            }
            return _mapper.Map<CartDto>(cart);
        }

        public async Task<bool> RemoveFromCartAsync(int customerId, int cartItemId)
        {
            var cart = await _cartRepository.GetCartByIdAsync(customerId);
            if (cart == null)
            {
                return false;
            }

            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.CartItemId == cartItemId);
            if (cartItem == null)
            {
                return false;
            }

            return await _cartRepository.RemoveCartItemAsync(cartItemId);
        }

        public async Task<CartDto> UpdateCartItemAsync(int customerId, int cartItemId, UpdateCartItemDto updateDto)
        {
            if (updateDto.Quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }

            var cart = await _cartRepository.GetCartByIdAsync(customerId);
            if (cart == null)
            {
                throw new ArgumentException("Cart not found");
            }

            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.CartItemId == cartItemId);
            if (cartItem == null)
            {
                throw new ArgumentException("Cart item not found");
            }

            var product = await _productRepository.GetProductByIdAsync(cartItem.ProductId);
            if (product == null)
            {
                throw new ArgumentException("Product not found");
            }

            if (product.Stock < updateDto.Quantity)
            {
                throw new ArgumentException($"Insufficient stock. Available: {product.Stock}, Requested: {updateDto.Quantity}");
            }

            cartItem.Price = product.Price;
            await _cartRepository.UpdateCartItemAsync(cartItemId, updateDto.Quantity);

            cart = await _cartRepository.GetCartByIdAsync(customerId);
            return _mapper.Map<CartDto>(cart);
        }
    }
}
