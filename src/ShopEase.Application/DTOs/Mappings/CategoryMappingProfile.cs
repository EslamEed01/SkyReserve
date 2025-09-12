using AutoMapper;
using ShopEase.Application.DTOs.CategoryDto;
using ShopEase.Application.DTOs.CategoryDtos;
using ShopEase.Domain.Entities;

namespace ShopEase.Application.DTOs.Mappings
{
    public class CategoryMappingProfile : Profile
    {

        public CategoryMappingProfile()
        {

            CreateMap<Category, CateDto>();
            CreateMap<CateDto, Category>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

        }
    }
}
