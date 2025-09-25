using System.ComponentModel.DataAnnotations;

namespace Restaurants.Application.Restaurants.Dtos;

/*
 Validation attributes can be added to the properties to enforce validation rules.
 For example, the [Required] attribute can be used to ensure that a property is not null
 or empty, and the [StringLength] attribute can be used to specify the maximum length
 of a string property.
 Annotated validations are triggered in the controller by [ApiController] annotation.
 They are commented here because validation is handled with FluentValidation.
 */

public class CreateRestaurantDto
{
    // [StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    // [Required(ErrorMessage = "Category is required")]
    public string Category { get; set; } = default!;
    public bool HasDelivery { get; set; }

    // [EmailAddress(ErrorMessage = "Invalid email address")]
    public string? ContactEmail { get; set; }
    // [Phone(ErrorMessage = "Invalid phone number")]
    public string? ContactNumber { get; set; }
    
    public string? City { get; set; }
    public string? Street { get; set; }
    // [RegularExpression(@"^\d{2}-\d{3}$", ErrorMessage = "Postal code must be in the format XX-XXX")]
    public string? PostalCode { get; set; }
}