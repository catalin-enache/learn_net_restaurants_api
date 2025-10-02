using System.Formats.Asn1;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Restaurants.Application.Commands.CreateRestaurant;
using Restaurants.Application.Dishes.Dtos;
using Restaurants.Application.Restaurants;
using Restaurants.Application.Restaurants.Dtos;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;

namespace Restaurants.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddMediator(opts =>
        {
            opts.ServiceLifetime = ServiceLifetime.Scoped;
        });
        
        services.AddAutoMapper(
            cfg => { }, 
            // ServiceCollectionExtensions is just a marker type to tell AutoMapper
            // in which assembly to look for Profiles
            typeof(ServiceCollectionExtensions)
        );
        // registering all validators from the assembly containing CreateRestaurantCommandValidator
        // https://docs.fluentvalidation.net/en/latest/di.html
        // https://docs.fluentvalidation.net/en/latest/aspnet.html
        services.AddValidatorsFromAssemblyContaining<CreateRestaurantCommandValidator>();
        // enabling automatic validation in ASP.NET Core controllers
        // using SharpGrip.FluentValidation.AutoValidation.Mvc
        // https://github.com/SharpGrip/FluentValidation.AutoValidation
        services.AddFluentValidationAutoValidation();
    }
}