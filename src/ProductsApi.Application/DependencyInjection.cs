using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProductsApi.Application.Interfaces;
using ProductsApi.Application.Services;
using ProductsApi.Application.Validators;

namespace ProductsApi.Application;

/// <summary>
/// Dependency injection extensions for the Application layer.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>();

        return services;
    }
}

