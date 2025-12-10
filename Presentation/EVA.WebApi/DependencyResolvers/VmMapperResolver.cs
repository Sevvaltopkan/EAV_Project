using Microsoft.Extensions.DependencyInjection;
using EVA.WebApi.MappingProfiles;

namespace EVA.WebApi.DependencyResolvers
{
    public static class VmMapperResolver
    {
        public static void AddVmMapperService(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(VmMappingProfile));
        }
    }
}

