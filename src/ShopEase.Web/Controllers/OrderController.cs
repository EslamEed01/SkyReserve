using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopEase.Application.DTOs.OrderDTos;
using ShopEase.Application.Interfaces;

namespace ShopEase.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ICurrentCustomerService _currentCustomer;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderService orderService, ICurrentCustomerService currentCustomer, ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _currentCustomer = currentCustomer;
            _logger = logger;
        }




        /// <summary>
        /// get order by id
        /// </summary>

        [HttpGet("{orderId}")]
        public async Task<ActionResult<OrderResponse>> GetOrderById(int orderId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Claims: {Claims}", string.Join(", ", User.Claims.Select(c => $"{c.Type}: {c.Value}")));

            try
            {
                var customerId = await _currentCustomer.GetCurrentCustomerIdAsync();
                var order = await _orderService.GetOrderByIdAsync(orderId, cancellationToken);
                return Ok(order);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }



        /// <summary>
        /// create order
        /// </summary>

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] ShipmentDto dto, CancellationToken cancellationToken)
        {
            var customerId = await _currentCustomer.GetCurrentCustomerIdAsync();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var orderResponse = await _orderService.CreateOrderAsync(
                    shipmentDto: dto,
                    cancellationToken: cancellationToken);

                return CreatedAtAction(nameof(GetOrderById), new { orderId = orderResponse.OrderId }, orderResponse);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Failed to create order due to invalid operation.");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during order creation.");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }



        /// <summary>
        /// apply coupon to order
        /// </summary>

        [HttpPost("{orderId}/apply-coupon")]
        public async Task<IActionResult> ApplyCoupon(int orderId, [FromQuery] string couponCode, CancellationToken cancellationToken)
        {
            var customerId = await _currentCustomer.GetCurrentCustomerIdAsync();

            try
            {
                var success = await _orderService.ApplyCouponAsync(orderId, couponCode, cancellationToken);
                return success ? Ok(new { message = "Coupon applied successfully." }) : BadRequest();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }



        /// <summary>
        /// get orders for current customer
        /// </summary>

        [HttpGet("my-orders")]
        public async Task<ActionResult<List<OrderResponse>>> GetOrdersForCustomer(int orderId, CancellationToken cancellationToken)
        {
            var customerId = await _currentCustomer.GetCurrentCustomerIdAsync();
            var orders = await _orderService.GetOrderByIdAsync(orderId, cancellationToken);
            return Ok(orders);
        }




        /// <summary>
        /// cancel order
        /// </summary>

        [HttpPost("cancel/{orderId}")]
        public async Task<IActionResult> CancelOrder(int orderId, CancellationToken cancellationToken)
        {
            if (orderId <= 0)
            {
                return BadRequest(new { error = "Invalid order ID" });
            }

            try
            {
                var customerId = await _currentCustomer.GetCurrentCustomerIdAsync();
                _logger.LogInformation("Customer {CustomerId} attempting to cancel order {OrderId}", customerId, orderId);

                var isOwned = await _orderService.IsOrderOwnedByCustomerAsync(orderId, customerId);
                if (!isOwned)
                {
                    return NotFound(new { error = "Order not found or access denied" });
                }

                var result = await _orderService.CancelOrderAsync(orderId, cancellationToken);

                if (result)
                {
                    _logger.LogInformation("Order {OrderId} successfully cancelled by customer {CustomerId}", orderId, customerId);
                    return Ok(new
                    {
                        message = "Order cancelled successfully",
                        orderId = orderId,
                        cancelledAt = DateTime.UtcNow
                    });
                }

                return BadRequest(new { error = "Failed to cancel order" });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Failed to cancel order {OrderId}: {Message}", orderId, ex.Message);
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error cancelling order {OrderId}", orderId);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }
    }
}
