using AutoMapper;
using ShopEase.Application.DTOs.ReviewDTos;
using ShopEase.Domain.Entities;

namespace ShopEase.Application.DTOs.Mappings
{
    public class ReviewMappingProfile : Profile
    {
        public ReviewMappingProfile()
        {

            CreateMap<CreateReviewDto, Review>()
           .ForMember(dest => dest.CustomerId, opt => opt.Ignore())
           .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());


            CreateMap<UpdateReviewDto, Review>()
            .ForMember(dest => dest.ProductId, opt => opt.Ignore())
            .ForMember(dest => dest.CustomerId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForAllMembers(opt => opt.Condition(
                (src, dest, srcMember) => srcMember != null
            ));

            CreateMap<Review, ReviewDto>()
    .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.FirstName + " " + src.Customer.LastName))
    .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId));








        }


    }
}
