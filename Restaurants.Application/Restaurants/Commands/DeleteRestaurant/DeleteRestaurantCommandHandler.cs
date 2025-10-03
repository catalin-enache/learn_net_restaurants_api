using Mediator;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.DeleteRestaurant;

public class DeleteRestaurantCommandHandler(
    ILogger<DeleteRestaurantCommandHandler> logger,
    IRestaurantsRepository restaurantsRepository
    ) : IRequestHandler<DeleteRestaurantCommand, bool>
{
    public async ValueTask<bool> Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting restaurant with id: {id}", request.Id);
        var restaurant =  await restaurantsRepository.GetByIdAsync(request.Id);
        if (restaurant == null)
        {
            logger.LogWarning("Restaurant with id: {id} not found", request.Id);
            return false;
        }
        await restaurantsRepository.Delete(restaurant);
        return true;
    }
}