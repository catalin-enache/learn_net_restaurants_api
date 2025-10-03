using AutoMapper;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Restaurants.Dtos;

public class RestaurantsProfile : Profile
{
    public RestaurantsProfile()
    {

        CreateMap<UpdateRestaurantCommand, Restaurant>()
            .ForMember((dest) => dest.Address,
                (opt) =>
                    opt.MapFrom((src, r) => new Address
                    {
                        City = src.City ?? r.Address?.City,
                        Street = src.Street ?? r.Address?.Street,
                        PostalCode = src.PostalCode ?? r.Address?.PostalCode
                    }))
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        
        CreateMap<CreateRestaurantCommand, Restaurant>()
            .ForMember((dest) => dest.Address,
                (opt) =>
                    opt.MapFrom((src) => new Address
                    {
                        City = src.City,
                        Street = src.Street,
                        PostalCode = src.PostalCode
                    }));
        
        CreateMap<Restaurant, RestaurantDto>()
            .ForMember((dest) => dest.City,
                (opt) =>
                    opt.MapFrom((src) => src.Address == null ? null : src.Address.City))
            .ForMember((dest) => dest.Street,
                (opt) =>
                    opt.MapFrom((src) => src.Address == null ? null : src.Address.Street))
            .ForMember((dest) => dest.PostalCode,
                (opt) =>
                    opt.MapFrom((src) => src.Address == null ? null : src.Address.PostalCode))
            .ForMember((dest) => dest.Dishes,
                (opt) =>
                    opt.MapFrom((src) => src.Address == null ? null : src.Dishes));
        
    }
}