using Microsoft.Extensions.DependencyInjection;

namespace EVA.Application.DependencyResolvers
{
    public static class HandlerResolver
    {
        public static void AddHandlerService(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(HandlerResolver).Assembly));
        }
    }
}

