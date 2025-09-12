using AutoMapper;
using ShopEase.Application.DTOs.CartDTos;
using ShopEase.Domain.Entities;

namespace ShopEase.Application.DTOs.Mappings
{
    public class CartMappingProfile : Profile
    {
        public CartMappingProfile()
        {
            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.ProductImageUrl, opt => opt.MapFrom(src => src.Product.ImageUrl))
                .ForMember(dest => dest.ProductSku, opt => opt.MapFrom(src => src.Product.SKU))
                .ForMember(dest => dest.AvailableStock, opt => opt.MapFrom(src => src.Product.Stock));

            CreateMap<Cart, CartDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.CartItems))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.CartItems.Sum(i => i.Price * i.Quantity)));

            CreateMap<CartItemDto, CartItem>()
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.UnitPrice));

            CreateMap<AddToCartDto, CartItem>();
            CreateMap<UpdateCartItemDto, CartItem>();
        }
    }
}
