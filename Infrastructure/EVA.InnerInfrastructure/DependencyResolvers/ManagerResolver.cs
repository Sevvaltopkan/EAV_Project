using Microsoft.Extensions.DependencyInjection;
using EVA.Application.ManagerInterfaces;
using EVA.InnerInfrastructure.ManagerConcretes;

namespace EVA.InnerInfrastructure.DependencyResolvers
{
    public static class ManagerResolver
    {
        public static void AddManagerService(this IServiceCollection services)
        {
            services.AddScoped<IAppUserManager, AppUserManager>();
            services.AddScoped<IAppUserProfileManager, AppUserProfileManager>();
            services.AddScoped<ICategoryManager, CategoryManager>();
            services.AddScoped<IProductManager, ProductManager>();
            services.AddScoped<IOrderManager, OrderManager>();
            services.AddScoped<IOrderDetailManager, OrderDetailManager>();
            services.AddScoped<IAttributeManager, AttributeManager>();
            services.AddScoped<IProductAttributeValueManager, ProductAttributeValueManager>();
        }
    }
}

