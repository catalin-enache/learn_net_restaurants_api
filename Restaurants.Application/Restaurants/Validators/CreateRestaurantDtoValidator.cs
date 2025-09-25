using FluentValidation;
using Restaurants.Application.Restaurants.Dtos;

namespace Restaurants.Application.Restaurants.Validators;

public class CreateRestaurantDtoValidator : AbstractValidator<CreateRestaurantDto>
{
    
    private readonly List<string> _allowedCategories =
    [
        "Italian",
        "Chinese",
        "Indian",
        "Mexican",
        "American",
        "French",
        "Japanese",
        "Mediterranean"
    ];
    
    public CreateRestaurantDtoValidator()
    {
        RuleFor((dto) => dto.Name)
            .Length(3, 100);
        RuleFor((dto) => dto.Description)
            .NotEmpty()
            .WithMessage("Description is required");
        RuleFor((dto) => dto.Category)
            .Must(_allowedCategories.Contains)
            .WithMessage("Category must be one of the predefined categories: " +
                         string.Join(", ", _allowedCategories));
            // .Custom((value, context) =>
            // {
            //     if (!_allowedCategories.Contains(value))
            //     {
            //         context.AddFailure("Category must be one of the predefined categories: " +
            //                            string.Join(", ", _allowedCategories));
            //     }
            // });
        RuleFor((dto) => dto.ContactEmail)
            .EmailAddress()
            .When((dto) => !string.IsNullOrEmpty(dto.ContactEmail))
            .WithMessage("Invalid email address");
        RuleFor((dto) => dto.ContactNumber)
            .Matches(@"^\+?[1-9]\d{1,14}$")
            .When((dto) => !string.IsNullOrEmpty(dto.ContactNumber))
            .WithMessage("Invalid phone number");
        RuleFor((dto) => dto.PostalCode)
            .Matches(@"^\d{2}-\d{3}$")
            .When((dto) => !string.IsNullOrEmpty(dto.PostalCode))
            .WithMessage("Postal code must be in the format XX-XXX");
    }
}