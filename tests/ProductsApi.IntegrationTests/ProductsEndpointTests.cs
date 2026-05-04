using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using ProductsApi.Application.DTOs;

namespace ProductsApi.IntegrationTests;

[Collection("Integration")]
public class ProductsEndpointTests
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public ProductsEndpointTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<string> GetTokenAsync()
    {
        var loginRequest = new LoginRequest
        {
            Username = "admin",
            Password = "P@ssw0rd123!"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/token", loginRequest);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(content);
        return json.RootElement.GetProperty("data").GetProperty("token").GetString()!;
    }

    private void SetAuthHeader(string token)
    {
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    #region Authentication Tests

    [Fact]
    public async Task GetProducts_WithoutAuth_ShouldReturn401()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/products");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateProduct_WithoutAuth_ShouldReturn401()
    {
        // Arrange
        var product = new CreateProductRequest
        {
            Name = "Test",
            Colour = "Red",
            Price = 10,
            SKU = "TST-001"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/products", product);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AuthToken_WithInvalidCredentials_ShouldReturn401()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Username = "wrong",
            Password = "wrong"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/token", loginRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AuthToken_WithValidCredentials_ShouldReturnToken()
    {
        // Act
        var token = await GetTokenAsync();

        // Assert
        token.Should().NotBeNullOrEmpty();
    }

    #endregion

    #region Product CRUD Tests

    [Fact]
    public async Task CreateProduct_WithValidData_ShouldReturn201()
    {
        // Arrange
        var token = await GetTokenAsync();
        SetAuthHeader(token);

        var product = new CreateProductRequest
        {
            Name = "Integration Test Product",
            Description = "Created during integration test",
            Colour = "Blue",
            Price = 49.99m,
            SKU = $"INT-{Guid.NewGuid():N}"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/products", product);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var content = await response.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(content);
        json.RootElement.GetProperty("success").GetBoolean().Should().BeTrue();
        json.RootElement.GetProperty("data").GetProperty("name").GetString().Should().Be("Integration Test Product");
    }

    [Fact]
    public async Task CreateProduct_WithInvalidData_ShouldReturn400()
    {
        // Arrange
        var token = await GetTokenAsync();
        SetAuthHeader(token);

        var product = new CreateProductRequest
        {
            Name = "",  // Invalid: empty name
            Colour = "",  // Invalid: empty colour
            Price = -5,  // Invalid: negative price
            SKU = ""  // Invalid: empty SKU
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/products", product);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var content = await response.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(content);
        json.RootElement.GetProperty("success").GetBoolean().Should().BeFalse();
        json.RootElement.GetProperty("errors").GetArrayLength().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetAllProducts_WithAuth_ShouldReturn200()
    {
        // Arrange
        var token = await GetTokenAsync();
        SetAuthHeader(token);

        // Seed a product first
        var product = new CreateProductRequest
        {
            Name = "Seed Product",
            Colour = "Green",
            Price = 15m,
            SKU = $"SEED-{Guid.NewGuid():N}"
        };
        await _client.PostAsJsonAsync("/api/v1/products", product);

        // Act
        var response = await _client.GetAsync("/api/v1/products");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(content);
        json.RootElement.GetProperty("success").GetBoolean().Should().BeTrue();
        json.RootElement.GetProperty("data").GetArrayLength().Should().BeGreaterThanOrEqualTo(1);
    }

    [Fact]
    public async Task GetProducts_FilterByColour_ShouldReturnFilteredResults()
    {
        // Arrange
        var token = await GetTokenAsync();
        SetAuthHeader(token);

        // Seed products with different colours (unique SKUs to avoid conflicts)
        await _client.PostAsJsonAsync("/api/v1/products", new CreateProductRequest
        {
            Name = "Red Item",
            Colour = "Red",
            Price = 10m,
            SKU = $"FILT-RED-{Guid.NewGuid():N}"
        });

        await _client.PostAsJsonAsync("/api/v1/products", new CreateProductRequest
        {
            Name = "Yellow Item",
            Colour = "Yellow",
            Price = 20m,
            SKU = $"FILT-YEL-{Guid.NewGuid():N}"
        });

        // Act — filter by Red
        var response = await _client.GetAsync("/api/v1/products?colour=Red");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(content);
        var products = json.RootElement.GetProperty("data");
        products.GetArrayLength().Should().BeGreaterThanOrEqualTo(1);

        // All returned products should be Red
        foreach (var p in products.EnumerateArray())
        {
            p.GetProperty("colour").GetString().Should().Be("Red");
        }
    }

    #endregion
}
