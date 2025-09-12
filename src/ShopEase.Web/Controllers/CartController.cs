using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopEase.Application.DTOs.CartDTos;
using ShopEase.Application.Interfaces;
using ShopEase.Domain.Interfaces.Repositories;
using ShopEase.Infrastructure.Data;

namespace ShopEase.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class CartController : ControllerBase
    {
        private readonly ICartApplicationService _cartService;
        private readonly ICurrentCustomerService _currentCustomer;
        private readonly ICurrentCustomerRepository _currentCustomerRepository;

        public CartController(ICartApplicationService cartService, ShopEaseDbContext easeDbContext, ICurrentCustomerService currentCustomer, ICurrentCustomerRepository currentCustomerRepository)
        {
            _cartService = cartService;
            _currentCustomer = currentCustomer;
            _currentCustomerRepository = currentCustomerRepository;
        }



        /// <summary>
        /// get current user's cart
        /// </summary>

        [HttpGet]
        public async Task<ActionResult<CartDto>> GetCart()
        {
            try
            {
                var customerId = await _currentCustomer.GetCurrentCustomerIdAsync();
                var cart = await _cartService.GetCartAsync(customerId);
                return Ok(cart);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the cart", error = ex.Message });
            }
        }


        /// <summary>
        /// add item to cart
        /// </summary>

        [HttpPost("items")]
        public async Task<ActionResult<CartDto>> AddToCart([FromBody] AddToCartDto addToCartDto)
        {

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User not authenticated.");
            }

            var cartDto = await _cartService.AddToCartAsync(userId, addToCartDto);

            return Ok(cartDto);
        }



        /// <summary>
        /// update cart item
        /// </summary>


        [HttpPut("items/{cartItemId}")]
        public async Task<ActionResult<CartDto>> UpdateCartItem(int cartItemId, [FromBody] UpdateCartItemDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var customerId = await _currentCustomer.GetCurrentCustomerIdAsync();
                var cart = await _cartService.UpdateCartItemAsync(customerId, cartItemId, updateDto);
                return Ok(cart);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating cart item", error = ex.Message });
            }
        }




        /// <summary>
        /// remove item from cart
        /// </summary>

        [HttpDelete("items/{cartItemId}")]
        public async Task<ActionResult> RemoveFromCart(int cartItemId)
        {
            try
            {
                var customerId = await _currentCustomer.GetCurrentCustomerIdAsync();
                var result = await _cartService.RemoveFromCartAsync(customerId, cartItemId);

                if (!result)
                    return NotFound(new { message = "Cart item not found" });

                return Ok(new { message = "Item removed from cart successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while removing item from cart", error = ex.Message });
            }
        }



        /// <summary>
        /// clear cart
        /// </summary>

        [HttpDelete("clear")]
        public async Task<ActionResult> ClearCart()
        {
            try
            {
                var customerId = await _currentCustomer.GetCurrentCustomerIdAsync();
                var result = await _cartService.ClearCartAsync(customerId);

                if (!result)
                    return NotFound(new { message = "Cart not found or already empty" });

                return Ok(new { message = "Cart cleared successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while clearing the cart", error = ex.Message });
            }
        }



    }
}
