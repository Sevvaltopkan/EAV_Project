using AutoMapper;
using EVA.Application.DTOClasses;
using EVA.WebApi.RequestModels.Categories;
using EVA.WebApi.RequestModels.Products;
using EVA.WebApi.RequestModels.Attributes;
using EVA.WebApi.ResponseModels.Categories;
using EVA.WebApi.ResponseModels.Products;
using EVA.WebApi.ResponseModels.Attributes;

namespace EVA.WebApi.MappingProfiles
{
    public class VmMappingProfile : Profile
    {
        public VmMappingProfile()
        {
            // Category mappings
            CreateMap<CreateCategoryRequestModel, CategoryDto>();
            CreateMap<UpdateCategoryRequestModel, CategoryDto>();
            CreateMap<CategoryDto, CategoryResponseModel>();
            
            // Product mappings
            CreateMap<CreateProductRequestModel, ProductDto>();
            CreateMap<UpdateProductRequestModel, ProductDto>();
            CreateMap<ProductDto, ProductResponseModel>();
            
            // Attribute mappings (EAV)
            CreateMap<CreateAttributeRequestModel, AttributeDto>();
            CreateMap<UpdateAttributeRequestModel, AttributeDto>();
            CreateMap<AttributeDto, AttributeResponseModel>();
            
            // ProductAttributeValue mappings (EAV)
            CreateMap<CreateProductAttributeValueRequestModel, ProductAttributeValueDto>();
            CreateMap<ProductAttributeValueDto, ProductAttributeValueResponseModel>();
        }
    }
}

