using Microsoft.AspNetCore.Identity;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Persistence;

namespace Restaurants.Infrastructure.Seeders;


internal class RestaurantSeeder(RestaurantsDbContext dbContext) : IRestaurantSeeder
{
    public async Task Seed()
    {
        if (await dbContext.Database.CanConnectAsync())
        {
            if (!dbContext.Restaurants.Any())
            {
                var restaurants = GetRestaurants();
                await dbContext.Restaurants.AddRangeAsync(restaurants);
                await dbContext.SaveChangesAsync();
            }

            if (!dbContext.Roles.Any())
            {
                var roles = GetRoles();
                await dbContext.Roles.AddRangeAsync(roles);
                await dbContext.SaveChangesAsync();
            }
        }
    }
    
    private IEnumerable<IdentityRole> GetRoles()
    {
        var roles = new List<IdentityRole>
        {
            new(UserRoles.User)
            {
                NormalizedName = UserRoles.User.ToUpper()
            },
            new(UserRoles.Owner)
            {
                NormalizedName = UserRoles.Owner.ToUpper()
            },
            new(UserRoles.Admin)
            {
                NormalizedName = UserRoles.Admin.ToUpper()
            }
        };

        return roles;
    }

    private static List<Restaurant> GetRestaurants()
    {
        var restaurants = new List<Restaurant>
        {
            new()
            {
                Name = "KFC",
                Category = "Fast Food",
                Description = "Kentucky Fried Chicken",
                HasDelivery = true,
                ContactEmail = "",
                ContactNumber = "123456789",
                Address = new Address
                {
                    City = "New York",
                    Street = "5th Avenue",
                    PostalCode = "10001"
                },
                Dishes = new List<Dish>
                {
                    new()
                    {
                        Name = "Chicken Nuggets",
                        Description = "Crispy chicken nuggets",
                        Price = 5.99m,
                        KiloCalories = 300
                    },
                    new()
                    {
                        Name = "French Fries",
                        Description = "Crispy french fries",
                        Price = 2.99m
                    }
                }
            },
            new()
            {
                Name = "McDonald's",
                Category = "Fast Food",
                Description = "American fast food chain",
                HasDelivery = true,
                ContactEmail = "",
                ContactNumber = "987654321",
                Address = new Address
                {
                    City = "Los Angeles",
                    Street = "Sunset Boulevard",
                    PostalCode = "90001"
                },
                Dishes = new List<Dish>
                {
                    new()
                    {
                        Name = "Big Mac",
                        Description = "Two all-beef patties, special sauce, lettuce, cheese, pickles, onions on a sesame seed bun",
                        Price = 7.99m,
                        KiloCalories = 1000
                    },
                    new()
                    {
                        Name = "McFlurry",
                        Description = "Soft serve ice cream with mix-ins",
                        Price = 3.99m
                    }
                }
            }
        };

        return restaurants;
    }
}