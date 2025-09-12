using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ShopEase.Application.DTOs.Payment;
using ShopEase.Application.Interfaces;
using Stripe;
using System.Security.Claims;

namespace ShopEase.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IStripePayment _stripePayment;
        private readonly ILogger<PaymentsController> _logger;
        private readonly IConfiguration _configuration;
        private readonly IOrderService _orderService;

        public PaymentsController(
            IStripePayment stripePayment,
            ILogger<PaymentsController> logger,
            IConfiguration configuration,
            IOrderService orderService)
        {
            _stripePayment = stripePayment;
            _logger = logger;
            _configuration = configuration;
            _orderService = orderService;
        }

        /// <summary>
        /// Creates a payment intent for processing payment
        /// </summary>
        /// <param name="request">Payment intent creation request</param>
        /// <returns>Payment intent response with client secret</returns>
        [HttpPost("create-payment-intent")]
        [EnableRateLimiting("CheckoutPolicy")]
        public async Task<ActionResult<PaymentIntentResponse>> CreatePaymentIntent(
            [FromBody] CreatePaymentIntentRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("User not authenticated");

                var response = await _stripePayment.CreatePaymentIntentForOrderAsync(request);

                _logger.LogInformation("Payment intent created for user {UserId}, amount: {Amount}",
                    userId, request.Amount);

                return Ok(response);
            }
            catch (StripeException stripeEx)
            {
                _logger.LogError(stripeEx, "Stripe error creating payment intent");
                return BadRequest(new { error = $"Payment processing error: {stripeEx.Message}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment intent");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        /// <summary>
        /// Handles Stripe webhooks for payment status updates
        /// </summary>
        /// <returns>Empty result</returns>
        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var webhookSecret = _configuration["Stripe:WebhookSecret"];

            if (string.IsNullOrEmpty(webhookSecret))
            {
                _logger.LogError("Stripe webhook secret not configured");
                return BadRequest("Webhook not properly configured");
            }

            try
            {
                var stripeEvent = EventUtility.ConstructEvent(json,
                    Request.Headers["Stripe-Signature"], webhookSecret);

                _logger.LogInformation("Received Stripe webhook: {EventType}", stripeEvent.Type);

                switch (stripeEvent.Type)
                {
                    case "payment_intent.succeeded":
                        var succeededPaymentIntent = (PaymentIntent)stripeEvent.Data.Object;
                        await HandlePaymentSucceeded(succeededPaymentIntent);
                        break;

                    case "payment_intent.canceled":
                        var canceledPaymentIntent = (PaymentIntent)stripeEvent.Data.Object;
                        await HandlePaymentCanceled(canceledPaymentIntent);
                        break;
                }

                return Ok();
            }
            catch (StripeException)
            {
                return BadRequest("Invalid signature");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing webhook");
                return StatusCode(500);
            }
        }

        /// <summary>
        /// Handles successful payment events
        /// </summary>
        private async Task HandlePaymentSucceeded(PaymentIntent paymentIntent)
        {
            try
            {
                _logger.LogInformation("Payment succeeded: {PaymentIntentId}", paymentIntent.Id);

                var orderId = await _orderService.GetOrderIdByPaymentIntentAsync(paymentIntent.Id);
                if (orderId.HasValue)
                {
                    _logger.LogInformation("Order {OrderId} payment confirmed", orderId.Value);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling payment success");
            }
        }

        /// <summary>
        /// Handles canceled payment events
        /// </summary>
        private async Task HandlePaymentCanceled(PaymentIntent paymentIntent)
        {
            try
            {
                _logger.LogInformation("Payment canceled: {PaymentIntentId}", paymentIntent.Id);

                var orderId = await _orderService.GetOrderIdByPaymentIntentAsync(paymentIntent.Id);
                if (orderId.HasValue)
                {
                    await _orderService.CancelOrderAsync(orderId.Value);
                    _logger.LogInformation("Order {OrderId} canceled", orderId.Value);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling payment cancellation");
            }
        }
    }
}
