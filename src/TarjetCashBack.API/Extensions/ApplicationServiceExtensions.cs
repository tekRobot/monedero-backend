using FluentValidation;
using FluentValidation.AspNetCore;
using TarjetCashBack.Application.Mappings;

namespace TarjetCashBack.API.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfile).Assembly));

        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssembly(typeof(MappingProfile).Assembly);

        return services;
    }
}
