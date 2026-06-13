using UnitConversion.Application.Features.Conversions.Interfaces;
using UnitConversion.Application.Features.Conversions.Services;
using UnitConversion.Application.Interfaces;
using UnitConversion.Infrastructure.Registries;

namespace UnitConversion.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection
       AddApplicationServices(
           this IServiceCollection services)
        {
            services.AddScoped<
                IConversionService,
                ConversionService>();

            services.AddSingleton<
                IUnitRegistry,
                HardcodedUnitRegistry>();

            return services;
        }
    }
}
