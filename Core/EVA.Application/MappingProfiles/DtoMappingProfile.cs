using AutoMapper;
using EVA.Application.DTOClasses;
using EVA.Domain.Entities;

namespace EVA.Application.MappingProfiles
{
    public class DtoMappingProfile : Profile
    {
        public DtoMappingProfile()
        {
            CreateMap<AppUserDto, AppUser>().ReverseMap();
            CreateMap<AppUserProfileDto, AppUserProfile>().ReverseMap();
            CreateMap<CategoryDto, Category>().ReverseMap();
            CreateMap<ProductDto, Product>().ReverseMap();
            CreateMap<OrderDto, Order>().ReverseMap();
            CreateMap<OrderDetailDto, OrderDetail>().ReverseMap();
            CreateMap<AttributeDto, EVA.Domain.Entities.Attribute>().ReverseMap();
            CreateMap<ProductAttributeValueDto, ProductAttributeValue>().ReverseMap();
        }
    }
}

