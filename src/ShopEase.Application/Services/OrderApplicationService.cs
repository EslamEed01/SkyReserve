using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
using ShopEase.Application.DTOs.OrderDTos;
using ShopEase.Application.Interfaces;
using ShopEase.Domain.Entities;
using ShopEase.Domain.Entities.ValueObjects;
using ShopEase.Domain.Interfaces.Repositories;
using System.Text.Json;

namespace ShopEase.Application.Services
{
    public class OrderApplicationService : IOrderService
    {

        private readonly IOrderRepository _orderRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IMapper _mapper;
        private readonly PaymentProcessor _paymentProcessor;
        private readonly ICustomerPreferenceService _customerPreferenceService;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICouponRepository _couponRepository;
        private readonly ICurrentCustomerService _currentCustomerService;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IShipmentRepository _shipmentRepository;
        private readonly IDistributedCache _cache;

        public OrderApplicationService(IOrderRepository orderRepository, ICartRepository cartRepository, IMapper mapper,
            PaymentProcessor paymentProcessor, ICustomerPreferenceService customerPreferenceService, ICouponRepository couponRepository,
            IProductRepository productRepository, IUnitOfWork unitOfWork, ICurrentCustomerService currentCustomerService, IPaymentRepository paymentRepository,
            IShipmentRepository shipmentRepository, IDistributedCache cache)
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _mapper = mapper;
            _paymentProcessor = paymentProcessor;
            _customerPreferenceService = customerPreferenceService;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _couponRepository = couponRepository;
            _currentCustomerService = currentCustomerService;
            _paymentRepository = paymentRepository;
            _shipmentRepository = shipmentRepository;
            _cache = cache;
        }

        public async Task<bool> ApplyCouponAsync(int orderId, string couponCode, CancellationToken cancellationToken = default)
        {

            var customerId = await _currentCustomerService.GetCurrentCustomerIdAsync();
            using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
                if (order == null || order.CustomerId != customerId)
                    throw new InvalidOperationException("Invalid order or customer.");

                var coupon = await _couponRepository.GetByCodeAsync(couponCode, cancellationToken);
                if (coupon == null || !coupon.IsActive || coupon.EndDate < DateTime.UtcNow || coupon.StartDate < DateTime.UtcNow)
                    throw new InvalidOperationException("Coupon is invalid or expired.");

                decimal totalAmount = order.OrderItems.Sum(item => item.Price * item.Quantity);

                if (totalAmount < coupon.MinOrderAmount)
                    throw new InvalidOperationException("Order total is below the minimum required for this coupon.");

                decimal discountValue = coupon.DiscountType switch
                {
                    "Percentage" => totalAmount * (coupon.DiscountAmount / 100),
                    "Fixed" => coupon.DiscountAmount,
                    _ => throw new InvalidOperationException("Unsupported discount type.")
                };

                var discount = new Discount(coupon.CouponId, discountValue);
                order.ApplyDiscount(discount);


                await _orderRepository.UpdateAsync(order, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return true;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }

        }

        public async Task<bool> CancelOrderAsync(int orderId, CancellationToken cancellationToken = default)
        {
            var customerId = await _currentCustomerService.GetCurrentCustomerIdAsync();
            using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
                if (order == null)
                    throw new InvalidOperationException("Order not found.");

                if (order.CustomerId != customerId)
                    throw new InvalidOperationException("Access denied: Order does not belong to current customer.");

                var cancelledStatus = await _orderRepository.GetByNameAsync("Canceled", cancellationToken);
                if (cancelledStatus == null)
                    throw new InvalidOperationException("Canceled status not found in system.");

                if (order.StatusId == cancelledStatus.StatusId)
                    throw new InvalidOperationException("Order is already cancelled.");

                if (order.Status?.Name?.ToLower() == "delivered")
                    throw new InvalidOperationException("Cannot cancel delivered orders.");

                if (order.Status?.Name?.ToLower() == "shipped")
                    throw new InvalidOperationException("Cannot cancel shipped orders. Please contact support for returns.");

                foreach (var item in order.OrderItems)
                {
                    await _productRepository.IncreaseStockAsync(item.ProductId, item.Quantity, cancellationToken);
                }

                order.StatusId = cancelledStatus.StatusId;

                await _orderRepository.UpdateAsync(order, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                string cacheKey = $"order:{customerId}:{orderId}";
                await _cache.RemoveAsync(cacheKey, cancellationToken);

                return true;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }

        }

        public async Task<OrderResponse> CreateOrderAsync(ShipmentDto shipmentDto, CancellationToken cancellationToken = default)
        {

            var customerId = await _currentCustomerService.GetCurrentCustomerIdAsync();
            var cart = await _cartRepository.GetCartByIdAsync(customerId);
            if (cart == null || !cart.CartItems.Any())
            {
                throw new InvalidOperationException("Cart is empty or does not exist.");
            }
            decimal total = 0;
            var validatedOrderItems = new List<OrderItem>();

            foreach (var cartItem in cart.CartItems)
            {
                var product = await _productRepository.GetProductByIdAsync(cartItem.ProductId);
                if (product == null)
                {
                    throw new InvalidOperationException($"Product with ID {cartItem.ProductId} not found.");
                }

                if (product.Stock < cartItem.Quantity)
                {
                    throw new InvalidOperationException($"Insufficient stock for product {product.Name}");
                }

                total += cartItem.Quantity * product.Price;

                validatedOrderItems.Add(new OrderItem
                {
                    ProductId = product.ProductId,
                    Quantity = cartItem.Quantity,
                    Price = product.Price
                });
            }


            using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var shipment = _mapper.Map<Shipment>(shipmentDto);
                await _shipmentRepository.AddAsync(shipment);

                foreach (var item in validatedOrderItems)
                {
                    await _productRepository.DecreaseStockAsync(item.ProductId, item.Quantity, cancellationToken);
                }

                var order = new Order
                {

                    CustomerId = customerId,
                    ShipmentId = shipment.ShipmentId,
                    TotalPrice = total,
                    OrderItems = validatedOrderItems,

                };

                await _orderRepository.CreateOrderAsync(order, cancellationToken);

                await _cartRepository.ClearCartAsync(customerId);

                await transaction.CommitAsync(cancellationToken);

                return _mapper.Map<OrderResponse>(order);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);


                throw;
            }
        }


        public async Task<OrderResponse> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default)
        {
            var customerId = await _currentCustomerService.GetCurrentCustomerIdAsync();
            string cacheKey = $"order:{customerId}:{orderId}";

            var cachedOrder = await _cache.GetStringAsync(cacheKey, cancellationToken);
            if (!string.IsNullOrEmpty(cachedOrder))
            {
                return JsonSerializer.Deserialize<OrderResponse>(cachedOrder)!;
            }

            var order = await _orderRepository.GetOrderForCustomerAsync(orderId, customerId, cancellationToken);

            if (order == null)
                throw new InvalidOperationException("Order not found or access denied.");

            var response = _mapper.Map<OrderResponse>(order);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
            };

            await _cache.SetStringAsync(
                cacheKey,
                JsonSerializer.Serialize(response),
                options,
                cancellationToken
            );

            return response;
        }



        public async Task<bool> IsOrderOwnedByCustomerAsync(int orderId, int customerId, CancellationToken cancellationToken = default)
        {
            return await _orderRepository.ExistsAsync(order =>
                    order.OrderId == orderId && order.CustomerId == customerId, cancellationToken);
        }

        public async Task<int?> GetOrderIdByPaymentIntentAsync(string paymentIntentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var payment = await _paymentRepository.GetByIdAsync(paymentIntentId, cancellationToken);
                if (payment == null)
                    return null;

                var order = await _orderRepository.GetByIdAsync(payment.PaymentId, cancellationToken);
                return order?.OrderId;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private async Task<string?> GetStatusNameById(int statusId, CancellationToken cancellationToken)
        {
            try
            {
                var allStatuses = await _orderRepository.GetAllStatusesAsync(cancellationToken);
                return allStatuses.FirstOrDefault(s => s.StatusId == statusId)?.Name;
            }
            catch
            {
                return null;
            }
        }
    }
}
