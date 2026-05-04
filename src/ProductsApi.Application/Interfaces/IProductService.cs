using ProductsApi.Application.DTOs;

namespace ProductsApi.Application.Interfaces;

/// <summary>
/// Service contract for product business logic.
/// </summary>
public interface IProductService
{
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ProductResponse>> GetByColourAsync(string colour, CancellationToken cancellationToken = default);
}
