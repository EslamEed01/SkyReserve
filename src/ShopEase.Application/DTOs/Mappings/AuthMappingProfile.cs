using AutoMapper;
using ShopEase.Application.DTOs.Contract.Authentication;
using ShopEase.Domain.Entities;

namespace ShopEase.Application.DTOs.Mappings
{
    public class AuthMappingProfile : Profile
    {
        public AuthMappingProfile()
        {
            CreateMap<RegisterRequest, ApplicationUser>();

        }

    }
}
