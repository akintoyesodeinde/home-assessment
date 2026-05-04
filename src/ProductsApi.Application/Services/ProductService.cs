using Microsoft.Extensions.Logging;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Interfaces;
using ProductsApi.Application.Mappings;

namespace ProductsApi.Application.Services;

/// <summary>
/// Business logic service for product operations.
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IProductRepository repository, ILogger<ProductService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating product with SKU: {SKU}", request.SKU);

        // Check SKU uniqueness
        var skuNormalized = request.SKU.Trim().ToUpperInvariant();
        var skuExists = await _repository.ExistsBySkuAsync(skuNormalized, cancellationToken);
        if (skuExists)
        {
            _logger.LogWarning("Duplicate SKU detected: {SKU}", skuNormalized);
            throw new InvalidOperationException($"A product with SKU '{skuNormalized}' already exists.");
        }

        var product = request.ToEntity();
        var created = await _repository.AddAsync(product, cancellationToken);

        _logger.LogInformation("Product created successfully with Id: {ProductId}", created.Id);
        return created.ToResponse();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving all products");
        var products = await _repository.GetAllAsync(cancellationToken);
        return products.ToResponseList();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ProductResponse>> GetByColourAsync(string colour, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving products filtered by colour: {Colour}", colour);
        var products = await _repository.GetByColourAsync(colour.Trim(), cancellationToken);
        return products.ToResponseList();
    }
}
