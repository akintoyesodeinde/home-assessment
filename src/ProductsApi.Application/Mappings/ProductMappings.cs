using ProductsApi.Application.DTOs;
using ProductsApi.Domain.Entities;

namespace ProductsApi.Application.Mappings;

/// <summary>
/// Extension methods for mapping between Product entity and DTOs.
/// </summary>
public static class ProductMappings
{
    public static ProductResponse ToResponse(this Product product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Colour = product.Colour,
            Price = product.Price,
            SKU = product.SKU,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    public static Product ToEntity(this CreateProductRequest request)
    {
        return new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Colour = request.Colour.Trim(),
            Price = request.Price,
            SKU = request.SKU.Trim().ToUpperInvariant(),
            CreatedAt = DateTime.UtcNow
        };
    }

    public static IEnumerable<ProductResponse> ToResponseList(this IEnumerable<Product> products)
    {
        return products.Select(p => p.ToResponse());
    }
}
