using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Interfaces;

namespace ProductsApi.Api.Controllers.V1;

/// <summary>
/// Products API endpoints — secured with JWT Bearer authentication.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IValidator<CreateProductRequest> _validator;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductService productService,
        IValidator<CreateProductRequest> validator,
        ILogger<ProductsController> logger)
    {
        _productService = productService;
        _validator = validator;
        _logger = logger;
    }

    /// <summary>
    /// Create a new product.
    /// </summary>
    /// <param name="request">Product creation data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created product.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        // Validate request
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .Select(e => e.ErrorMessage)
                .ToList();
            return BadRequest(ApiResponse<object>.FailResponse(errors));
        }

        var product = await _productService.CreateAsync(request, cancellationToken);
        var response = ApiResponse<ProductResponse>.SuccessResponse(product, "Product created successfully.");

        return CreatedAtAction(nameof(GetAll), response);
    }

    /// <summary>
    /// Retrieve all products, optionally filtered by colour.
    /// </summary>
    /// <param name="colour">Optional colour filter (case-insensitive).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of products.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? colour,
        CancellationToken cancellationToken)
    {
        IEnumerable<ProductResponse> products;

        if (!string.IsNullOrWhiteSpace(colour))
        {
            _logger.LogInformation("Filtering products by colour: {Colour}", colour);
            products = await _productService.GetByColourAsync(colour, cancellationToken);
        }
        else
        {
            products = await _productService.GetAllAsync(cancellationToken);
        }

        return Ok(ApiResponse<IEnumerable<ProductResponse>>.SuccessResponse(products));
    }
}
