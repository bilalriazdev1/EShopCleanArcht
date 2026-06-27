using System;
using Microsoft.Extensions.DependencyInjection;
using MediatR;
using FluentValidation;
using EShop.Application.Customers.Commands.CreateCustomer;
using EShop.Application.Common.Behaviors;
using EShop.Application.Customers.Commands.UpdateCustomer;
using EShop.Application.Customers.Queries.GetCustomers;
using EShop.Application.Customers.Queries.GetCustomerById;

namespace EShop.Application
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);
            });

            services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            return services;
        }
    }
}