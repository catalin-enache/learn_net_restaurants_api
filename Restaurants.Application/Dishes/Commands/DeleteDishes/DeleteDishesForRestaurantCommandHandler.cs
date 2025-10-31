using AutoMapper;
using Mediator;
using Restaurants.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Dishes.Commands.CreateDish;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Commands.DeleteDishes;

public class DeleteDishesForRestaurantCommandHandler(
    ILogger<CreateDishCommandHandler> logger,
    IRestaurantsRepository restaurantRepository,
    IDishesRepository dishesRepository,
    IRestaurantAuthorizationService authorizationService
): IRequestHandler<DeleteDishesForRestaurantCommand>
{
    public async ValueTask<Unit> Handle(DeleteDishesForRestaurantCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting dishes for restaurant with id: {id}", request.RestaurantId);
        var restaurant = await restaurantRepository.GetByIdAsync(request.RestaurantId);
        
        if (restaurant == null)
            throw new NotFoundException(nameof(Restaurant), request.RestaurantId.ToString());
        
        if (!authorizationService.IsAuthorized(restaurant, ResourceOperation.Update))
            throw new ForbidException();
        
        await dishesRepository.Delete(restaurant.Dishes);
        return Unit.Value;
    }
}