using Restaurants.Domain.Entities;

namespace Restaurants.Application.Dishes.Dtos;

public class DishDto
{
    public int Id { get; init; }
    public int RestaurantId { get; init; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }
    public int? KiloCalories { get; set; }
   

    public static DishDto FromEntity(Dish dish) => new()
    {
        Id = dish.Id,
        RestaurantId = dish.RestaurantId,
        Name = dish.Name,
        Description = dish.Description,
        Price = dish.Price,
        KiloCalories = dish.KiloCalories,
    };
}