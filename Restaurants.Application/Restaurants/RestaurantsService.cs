using AutoMapper;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants;

public class RestaurantsService(
    IRestaurantsRepository restaurantsRepository,
    ILogger<RestaurantsService> logger,
    IMapper mapper
) : IRestaurantsService
{
    public async Task<IEnumerable<RestaurantDto>> GetAllRestaurants()
    {
        logger.LogInformation("Getting all restaurants");
        var restaurants = await restaurantsRepository.GetAllAsync();
        // maps IEnumerable<Restaurant> to IEnumerable<RestaurantDto>
        // using AutoMapper reading RestaurantsProfile
        var restaurantsDtos = mapper.Map<IEnumerable<RestaurantDto>>(restaurants);
        return restaurantsDtos!;
    }
    public async Task<RestaurantDto?> GetRestaurantById(int id)
    {
        logger.LogInformation("Getting restaurant by id: {id}", id);
        var restaurant = await restaurantsRepository.GetByIdAsync(id);
        var restaurantDto = mapper.Map<RestaurantDto?>(restaurant);
        return restaurantDto;
    }
    
    public async Task<int> Create(CreateRestaurantDto dto)
    {
        logger.LogInformation("Creating restaurant: {dto}", dto);
        var restaurant = mapper.Map<Restaurant>(dto);
        if (restaurant == null)
        {
            throw new ArgumentNullException(nameof(restaurant), "Mapped restaurant is null");
        }
        int id = await restaurantsRepository.Create(restaurant);
        return id;
    }
}