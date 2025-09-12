using AutoMapper;
using ShopEase.Application.DTOs.Contract.Roles;
using ShopEase.Domain.Entities;

namespace ShopEase.Application.DTOs.Mappings
{
    public class RoleMappingProfile : Profile
    {
        public RoleMappingProfile()
        {

            CreateMap<ApplicationRole, RoleResponse>();
            CreateMap<ApplicationRole, RoleDetailResponse>();
            CreateMap<RoleRequest, ApplicationRole>();




        }

    }
}
