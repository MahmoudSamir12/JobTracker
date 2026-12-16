using FluentValidation;
using JobTracker.Application.Mappings;
using JobTracker.Application.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace JobTracker.Web.DependencyInjection;

public static class WebServiceRegistration
{
    public static IServiceCollection AddWebServices(this IServiceCollection services)
    {
        // AutoMapper 13+ built-in DI: first arg is cfg action (empty = use defaults),
        // second arg is a type from the assembly to scan for Profile classes
        services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

        // FluentValidation — scans Application assembly for all validators
        services.AddValidatorsFromAssemblyContaining<CreateCountryValidator>();

        return services;
    }
}