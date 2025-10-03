using FluentValidation;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommandValidator : AbstractValidator<UpdateRestaurantCommand>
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
    
    public UpdateRestaurantCommandValidator()
    {
        RuleFor((dto) => dto.Name)
            .Length(3, 100);
        RuleFor((dto) => dto.Category)
            .Must((category) => category == null || _allowedCategories.Contains(category))
            .WithMessage("Category must be one of the predefined categories: " +
                         string.Join(", ", _allowedCategories));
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