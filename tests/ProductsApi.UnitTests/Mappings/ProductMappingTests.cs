using FluentAssertions;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Mappings;
using ProductsApi.Domain.Entities;

namespace ProductsApi.UnitTests.Mappings;

public class ProductMappingTests
{
    [Fact]
    public void ToResponse_ShouldMapAllFields()
    {
        // Arrange
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Test Product",
            Description = "Test Desc",
            Colour = "Red",
            Price = 25.50m,
            SKU = "TST-001",
            CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2024, 6, 1, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act
        var response = product.ToResponse();

        // Assert
        response.Id.Should().Be(product.Id);
        response.Name.Should().Be("Test Product");
        response.Description.Should().Be("Test Desc");
        response.Colour.Should().Be("Red");
        response.Price.Should().Be(25.50m);
        response.SKU.Should().Be("TST-001");
        response.CreatedAt.Should().Be(product.CreatedAt);
        response.UpdatedAt.Should().Be(product.UpdatedAt);
    }

    [Fact]
    public void ToEntity_ShouldMapAndNormalizeFields()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "  Test Product  ",
            Description = "  Test Desc  ",
            Colour = "  Red  ",
            Price = 25.50m,
            SKU = "  tst-001  "
        };

        // Act
        var entity = request.ToEntity();

        // Assert
        entity.Name.Should().Be("Test Product");
        entity.Description.Should().Be("Test Desc");
        entity.Colour.Should().Be("Red");
        entity.Price.Should().Be(25.50m);
        entity.SKU.Should().Be("TST-001"); // Uppercase + trimmed
        entity.Id.Should().NotBeEmpty();
        entity.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void ToResponseList_ShouldMapMultipleProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new Product { Id = Guid.NewGuid(), Name = "P1", Colour = "Red", Price = 10, SKU = "S1", CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "P2", Colour = "Blue", Price = 20, SKU = "S2", CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "P3", Colour = "Green", Price = 30, SKU = "S3", CreatedAt = DateTime.UtcNow }
        };

        // Act
        var responses = products.ToResponseList().ToList();

        // Assert
        responses.Should().HaveCount(3);
        responses[0].Name.Should().Be("P1");
        responses[1].Name.Should().Be("P2");
        responses[2].Name.Should().Be("P3");
    }
}
