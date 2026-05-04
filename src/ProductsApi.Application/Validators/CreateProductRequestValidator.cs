using FluentValidation;
using ProductsApi.Application.DTOs;

namespace ProductsApi.Application.Validators;

/// <summary>
/// Validation rules for creating a product.
/// </summary>
public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(200).WithMessage("Product name must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.");

        RuleFor(x => x.Colour)
            .NotEmpty().WithMessage("Colour is required.")
            .MaximumLength(50).WithMessage("Colour must not exceed 50 characters.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than zero.");

        RuleFor(x => x.SKU)
            .NotEmpty().WithMessage("SKU is required.")
            .MinimumLength(3).WithMessage("SKU must be at least 3 characters.")
            .MaximumLength(50).WithMessage("SKU must not exceed 50 characters.")
            .Matches(@"^[a-zA-Z0-9\-]+$").WithMessage("SKU must contain only letters, numbers, and hyphens.");
    }
}
