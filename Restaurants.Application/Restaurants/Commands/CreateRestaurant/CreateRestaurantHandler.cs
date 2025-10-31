using AutoMapper;
using Mediator;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Users;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantHandler(
        ILogger<CreateRestaurantHandler> logger,
        IMapper mapper,
        IRestaurantsRepository restaurantsRepository,
        IUserContext userContext
    ) : IRequestHandler<CreateRestaurantCommand, int>
{
    public async ValueTask<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var currentUser = userContext.GetCurrentUser();
        
        logger.LogInformation("{UserEmail} [{UserId}] is creating a new restaurant: {@request}", currentUser.Email, currentUser.Id, request);
        
        var restaurant = mapper.Map<Restaurant>(request);
        
        restaurant.OwnerId = currentUser.Id;
        
        if (restaurant == null)
        {
            throw new ArgumentNullException(nameof(restaurant), "Mapped restaurant is null");
        }
        
        int id = await restaurantsRepository.Create(restaurant);
        return id;
    }
}