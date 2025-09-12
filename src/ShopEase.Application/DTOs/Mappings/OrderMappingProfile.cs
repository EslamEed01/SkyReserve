using AutoMapper;
using ShopEase.Application.DTOs.OrderDTos;
using ShopEase.Domain.Entities;

namespace ShopEase.Application.DTOs.Mappings
{
    public class OrderMappingProfile : Profile
    {
        public OrderMappingProfile()
        {
            CreateMap<CartItem, OrderItem>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Product.Price))
                .ForMember(dest => dest.OrderItemId, opt => opt.Ignore())
                .ForMember(dest => dest.OrderId, opt => opt.Ignore())
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.Order, opt => opt.Ignore());


            CreateMap<OrderRequest, Order>().ForMember(dest => dest.CustomerId, opt => opt.Ignore());
            CreateMap<OrderItem, OrderItemDto>();



            CreateMap<Order, OrderResponse>()
                .ForMember(dest => dest.TotalPrice,
                    opt => opt.MapFrom(src => src.OrderItems.Sum(i => i.Price * i.Quantity)))
                .ForMember(dest => dest.DiscountValue,
                    opt => opt.MapFrom(src => src.DiscountValue))
                .ForMember(dest => dest.CouponId,
                    opt => opt.MapFrom(src => src.AppliedCouponId))
                .ForMember(dest => dest.StatusName,
                    opt => opt.MapFrom(src => src.Status != null ? src.Status.Name : "Unknown"))
                .ForMember(dest => dest.StatusMessage,
                    opt => opt.MapFrom(src => GetStatusMessage(src.Status != null ? src.Status.Name : "Unknown")));

            CreateMap<ShipmentDto, Shipment>()
                .ForMember(dest => dest.ShipmentId, opt => opt.Ignore())
                .ForMember(dest => dest.ShipmentDate, opt => opt.MapFrom(src => DateTime.UtcNow));
        }

        private static string GetStatusMessage(string statusName)
        {
            return statusName?.ToLower() switch
            {
                "pending" => "Order Pending for Payment",
                "processing" => "Order is Being Processed",
                "shipped" => "Order has been Shipped",
                "delivered" => "Order has been Delivered",
                "canceled" => "Order Cancelled",
                "refunded" => "Order has been Refunded",
                _ => "Order Status Unknown"
            };
        }
    }
}
