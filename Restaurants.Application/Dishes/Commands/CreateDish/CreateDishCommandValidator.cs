using FluentValidation;

namespace Restaurants.Application.Dishes.Commands.CreateDish;

public class CreateDishCommandValidator : AbstractValidator<CreateDishCommand>
{
    public CreateDishCommandValidator()
    {
        RuleFor((dish) => dish.Name)
            .NotEmpty()
            .Length(2, 100);
        RuleFor((dish) => dish.Description)
            .NotEmpty()
            .Length(5, 500);
        RuleFor((dish) => dish.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Price must be greater than or equal to 0");
        RuleFor((dish) => dish.KiloCalories)
            .GreaterThan(0)
            .When((dish) => dish.KiloCalories.HasValue)
            .WithMessage("KiloCalories must be greater than 0");
    }
}