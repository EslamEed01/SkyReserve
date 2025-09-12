using AutoMapper;
using ShopEase.Application.DTOs.ProductDTos;
using ShopEase.Domain.Entities;


namespace ShopEase.Application.DTOs.Mappings
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {

            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ProductId)); ;
            CreateMap<ProductDto, Product>();
            CreateMap<CreateProductDto, Product>();
            CreateMap<UpdateProductDto, Product>();

        }

    }
}
