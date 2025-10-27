using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;

namespace Restaurants.Application.Users.Commands;

public class UnassignUserRoleCommandHandler(
    ILogger<UnassignUserRoleCommandHandler> logger,
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager) : IRequestHandler<UnassignUserRoleCommand>
{
    public async ValueTask<Unit> Handle(UnassignUserRoleCommand command, CancellationToken cancellationToken)
    {
        logger.LogInformation("Unassigning role {@command} from user with email {email}", command.RoleName, command.UserEmail);
        var user = await userManager.FindByEmailAsync(command.UserEmail)
                   ??  throw new NotFoundException(nameof(User), command.UserEmail);
        var role = await roleManager.FindByNameAsync(command.RoleName)
            ?? throw new NotFoundException(nameof(IdentityRole), command.RoleName);
        
        await userManager.RemoveFromRoleAsync(user, role.Name!);
        return Unit.Value;
    }
}