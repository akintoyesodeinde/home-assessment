using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Interfaces;
using ProductsApi.Application.Services;
using ProductsApi.Domain.Entities;

namespace ProductsApi.UnitTests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly Mock<ILogger<ProductService>> _loggerMock;
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _loggerMock = new Mock<ILogger<ProductService>>();
        _sut = new ProductService(_repositoryMock.Object, _loggerMock.Object);
    }

    #region CreateAsync

    [Fact]
    public async Task CreateAsync_WithValidRequest_ShouldReturnProductResponse()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Test Product",
            Description = "A test product",
            Colour = "Red",
            Price = 29.99m,
            SKU = "TST-001"
        };

        _repositoryMock.Setup(r => r.ExistsBySkuAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product p, CancellationToken _) => p);

        // Act
        var result = await _sut.CreateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Test Product");
        result.Description.Should().Be("A test product");
        result.Colour.Should().Be("Red");
        result.Price.Should().Be(29.99m);
        result.SKU.Should().Be("TST-001");
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateSku_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Test Product",
            Colour = "Blue",
            Price = 10m,
            SKU = "DUPLICATE-SKU"
        };

        _repositoryMock.Setup(r => r.ExistsBySkuAsync("DUPLICATE-SKU", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var act = () => _sut.CreateAsync(request);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*DUPLICATE-SKU*already exists*");
    }

    [Fact]
    public async Task CreateAsync_ShouldNormalizeSku_ToUpperCase()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Test",
            Colour = "Green",
            Price = 5m,
            SKU = "lower-sku"
        };

        _repositoryMock.Setup(r => r.ExistsBySkuAsync("LOWER-SKU", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product p, CancellationToken _) => p);

        // Act
        var result = await _sut.CreateAsync(request);

        // Assert
        result.SKU.Should().Be("LOWER-SKU");
    }

    #endregion

    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new Product { Id = Guid.NewGuid(), Name = "Product 1", Colour = "Red", Price = 10m, SKU = "SKU-1", CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Product 2", Colour = "Blue", Price = 20m, SKU = "SKU-2", CreatedAt = DateTime.UtcNow }
        };

        _repositoryMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllAsync_WhenNoProducts_ShouldReturnEmptyList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product>());

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }

    #endregion

    #region GetByColourAsync

    [Fact]
    public async Task GetByColourAsync_ShouldReturnFilteredProducts()
    {
        // Arrange
        var redProducts = new List<Product>
        {
            new Product { Id = Guid.NewGuid(), Name = "Red Product", Colour = "Red", Price = 15m, SKU = "RED-1", CreatedAt = DateTime.UtcNow }
        };

        _repositoryMock.Setup(r => r.GetByColourAsync("Red", It.IsAny<CancellationToken>()))
            .ReturnsAsync(redProducts);

        // Act
        var result = await _sut.GetByColourAsync("Red");

        // Assert
        result.Should().HaveCount(1);
        result.First().Colour.Should().Be("Red");
    }

    [Fact]
    public async Task GetByColourAsync_WithNoMatchingProducts_ShouldReturnEmptyList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByColourAsync("Purple", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product>());

        // Act
        var result = await _sut.GetByColourAsync("Purple");

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByColourAsync_ShouldTrimColourInput()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByColourAsync("Red", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product>());

        // Act
        await _sut.GetByColourAsync("  Red  ");

        // Assert
        _repositoryMock.Verify(r => r.GetByColourAsync("Red", It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion
}
