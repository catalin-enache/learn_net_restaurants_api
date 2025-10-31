using AutoMapper;
using Mediator;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Interfaces;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Commands.CreateDish;

public class CreateDishCommandHandler(
    ILogger<CreateDishCommandHandler> logger,
    IRestaurantsRepository restaurantRepository,
    IDishesRepository dishesRepository,
    IMapper mapper,
    IRestaurantAuthorizationService authorizationService
) : IRequestHandler<CreateDishCommand, int>
{
    public async ValueTask<int> Handle(CreateDishCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating new dish {@DishRequest}", request);
        var restaurant =  await restaurantRepository.GetByIdAsync(request.RestaurantId);
        if (restaurant == null)
        {
            logger.LogWarning("Restaurant with id {Id} not found", request.RestaurantId);
            throw new NotFoundException(nameof(Restaurant), request.RestaurantId.ToString());
        }
        
        if (!authorizationService.IsAuthorized(restaurant, ResourceOperation.Update))
            throw new ForbidException();
        
        var dish = mapper.Map<Dish>(request);
        return await dishesRepository.Create(dish);
    }
}