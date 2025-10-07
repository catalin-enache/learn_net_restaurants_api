using AutoMapper;
using Mediator;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommandHandler(
    ILogger<UpdateRestaurantCommandHandler> logger,
    IRestaurantsRepository restaurantsRepository,
    IMapper mapper
    ) : IRequestHandler<UpdateRestaurantCommand, Restaurant>
{
    public async ValueTask<Restaurant> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating restaurant: {Id} with {@request}", request.Id, request);
        var restaurant = await restaurantsRepository.GetByIdAsync(request.Id);
        if (restaurant == null)
        {
            throw new NotFoundException(nameof(Restaurant), request.Id.ToString());
        }
        // THe mapper does what the following lines do.
        mapper.Map(request, restaurant);
        // restaurant.Name = request.Name ?? restaurant.Name;
        // restaurant.Description = request.Description ?? restaurant.Description;
        // restaurant.Category = request.Category ?? restaurant.Category;
        // restaurant.HasDelivery = request.HasDelivery ?? restaurant.HasDelivery;
        // restaurant.ContactEmail = request.ContactEmail;
        // restaurant.ContactNumber = request.ContactNumber;
        // restaurant.Address ??= new Address();
        // restaurant.Address.City = request.City;
        // restaurant.Address.Street = request.Street;
        // restaurant.Address.PostalCode = request.PostalCode;
        await restaurantsRepository.SaveChanges();
        return restaurant;

    }
}