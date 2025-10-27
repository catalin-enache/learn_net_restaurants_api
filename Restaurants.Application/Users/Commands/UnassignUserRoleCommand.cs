using Mediator;

namespace Restaurants.Application.Users.Commands;

public class UnassignUserRoleCommand : IRequest
{
    public string UserEmail { get; set; } = null!;
    public string RoleName { get; set; } = null!;
}