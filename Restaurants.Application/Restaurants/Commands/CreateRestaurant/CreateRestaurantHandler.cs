using AutoMapper;
using Mediator;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantHandler(
        ILogger<CreateRestaurantHandler> logger,
        IMapper mapper,
        IRestaurantsRepository restaurantsRepository
    ) : IRequestHandler<CreateRestaurantCommand, int>
{
    public async ValueTask<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating restaurant: {@request}", request);
        var restaurant = mapper.Map<Restaurant>(request);
        if (restaurant == null)
        {
            throw new ArgumentNullException(nameof(restaurant), "Mapped restaurant is null");
        }
        int id = await restaurantsRepository.Create(restaurant);
        return id;
    }
}