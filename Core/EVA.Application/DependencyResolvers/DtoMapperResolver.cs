using Microsoft.Extensions.DependencyInjection;
using EVA.Application.MappingProfiles;

namespace EVA.Application.DependencyResolvers
{
    public static class DtoMapperResolver
    {
        public static void AddDtoMapperService(this IServiceCollection services)
        {
            services.AddAutoMapper(
                typeof(DtoMappingProfile),
                typeof(CommandMappingProfile),
                typeof(ResultMappingProfile));
        }
    }
}

