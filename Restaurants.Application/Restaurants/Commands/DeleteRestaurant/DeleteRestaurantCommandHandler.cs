using Mediator;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Interfaces;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.DeleteRestaurant;

public class DeleteRestaurantCommandHandler(
    ILogger<DeleteRestaurantCommandHandler> logger,
    IRestaurantsRepository restaurantsRepository,
    IRestaurantAuthorizationService authorizationService
    ) : IRequestHandler<DeleteRestaurantCommand>
{
    public async ValueTask<Unit> Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting restaurant with id: {id}", request.Id);
        var restaurant =  await restaurantsRepository.GetByIdAsync(request.Id);
        
        if (restaurant == null)
            throw new NotFoundException(nameof(Restaurant), request.Id.ToString());
        
        if (!authorizationService.IsAuthorized(restaurant, ResourceOperation.Delete))
            throw new ForbidException();
        
        
        await restaurantsRepository.Delete(restaurant);
        return Unit.Value;
    }
}