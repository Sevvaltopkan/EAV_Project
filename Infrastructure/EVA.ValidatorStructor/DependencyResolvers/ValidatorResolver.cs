using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using EVA.ValidatorStructor.Behaviors;

namespace EVA.ValidatorStructor.DependencyResolvers
{
    public static class ValidatorResolver
    {
        public static void AddValidatorService(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(ValidatorResolver).Assembly);
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        }
    }
}

