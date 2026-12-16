using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace JobTracker.Application.DependencyInjection
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // AutoMapper and FluentValidation are registered in JobTracker.Web
            // because that is where the DI extension packages are installed.
            // This method exists as a clean extension point for future
            // application-layer services (e.g. MediatR pipeline behaviors).
            return services;

        }
    }
}
