using AutoMapper;
using Microsoft.AspNetCore.Identity.Data;
using ShopEase.Application.DTOs.Contract.Users;
using ShopEase.Domain.Entities;


namespace ShopEase.Application.DTOs.Mappings
{
    public class UserMappingProfile : Profile
    {

        public UserMappingProfile()
        {
            CreateMap<ApplicationUser, UserResponse>();
            CreateMap<ApplicationUser, UserProfileResponse>();

            CreateMap<UserWithRoles, UserResponse>()
           .ConstructUsing(src => new UserResponse(
                   src.User.Id,
                   src.User.FirstName,
                   src.User.LastName,
                   src.User.Email!,
                   src.User.IsDisabled,
                   src.Roles.ToList()
                                     ));

            CreateMap<UpdateUserRequest, ApplicationUser>();
            CreateMap<RegisterRequest, ApplicationUser>();


        }
    }
}
