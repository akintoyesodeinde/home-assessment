using FluentAssertions;
using FluentValidation.TestHelper;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Validators;

namespace ProductsApi.UnitTests.Validators;

public class CreateProductRequestValidatorTests
{
    private readonly CreateProductRequestValidator _validator;

    public CreateProductRequestValidatorTests()
    {
        _validator = new CreateProductRequestValidator();
    }

    [Fact]
    public void Should_HaveError_When_NameIsEmpty()
    {
        var model = new CreateProductRequest { Name = "", Colour = "Red", Price = 10, SKU = "TST-001" };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("Product name is required.");
    }

    [Fact]
    public void Should_HaveError_When_NameExceeds200Characters()
    {
        var model = new CreateProductRequest
        {
            Name = new string('A', 201),
            Colour = "Red",
            Price = 10,
            SKU = "TST-001"
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("Product name must not exceed 200 characters.");
    }

    [Fact]
    public void Should_HaveError_When_DescriptionExceeds2000Characters()
    {
        var model = new CreateProductRequest
        {
            Name = "Test",
            Description = new string('A', 2001),
            Colour = "Red",
            Price = 10,
            SKU = "TST-001"
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Should_HaveError_When_ColourIsEmpty()
    {
        var model = new CreateProductRequest { Name = "Test", Colour = "", Price = 10, SKU = "TST-001" };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Colour)
            .WithErrorMessage("Colour is required.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100.50)]
    public void Should_HaveError_When_PriceIsNotPositive(decimal price)
    {
        var model = new CreateProductRequest { Name = "Test", Colour = "Red", Price = price, SKU = "TST-001" };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Price)
            .WithErrorMessage("Price must be greater than zero.");
    }

    [Fact]
    public void Should_HaveError_When_SkuIsEmpty()
    {
        var model = new CreateProductRequest { Name = "Test", Colour = "Red", Price = 10, SKU = "" };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.SKU);
    }

    [Fact]
    public void Should_HaveError_When_SkuIsTooShort()
    {
        var model = new CreateProductRequest { Name = "Test", Colour = "Red", Price = 10, SKU = "AB" };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.SKU)
            .WithErrorMessage("SKU must be at least 3 characters.");
    }

    [Theory]
    [InlineData("SKU@001")]
    [InlineData("SKU 001")]
    [InlineData("SKU.001")]
    [InlineData("SKU_001")]
    public void Should_HaveError_When_SkuContainsInvalidCharacters(string sku)
    {
        var model = new CreateProductRequest { Name = "Test", Colour = "Red", Price = 10, SKU = sku };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.SKU)
            .WithErrorMessage("SKU must contain only letters, numbers, and hyphens.");
    }

    [Theory]
    [InlineData("SKU-001")]
    [InlineData("ABC123")]
    [InlineData("test-product-sku")]
    public void Should_NotHaveError_When_SkuIsValid(string sku)
    {
        var model = new CreateProductRequest { Name = "Test", Colour = "Red", Price = 10, SKU = sku };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(x => x.SKU);
    }

    [Fact]
    public void Should_NotHaveAnyErrors_When_ModelIsValid()
    {
        var model = new CreateProductRequest
        {
            Name = "Valid Product",
            Description = "A valid description",
            Colour = "Blue",
            Price = 29.99m,
            SKU = "VALID-SKU-001"
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
