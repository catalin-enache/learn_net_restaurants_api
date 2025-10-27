using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;

namespace Restaurants.Application.Users.Commands;

public class AssignUserRoleCommandHandler(
    ILogger<UpdateUserDetailsCommandHandler> logger,
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager) : IRequestHandler<AssignUserRoleCommand>
{
    public async ValueTask<Unit> Handle(AssignUserRoleCommand command, CancellationToken cancellationToken)
    {
        logger.LogInformation("Assigning role {@command} to user with email {email}", command.RoleName, command.UserEmail);
        var user = await userManager.FindByEmailAsync(command.UserEmail)
                   ??  throw new NotFoundException(nameof(User), command.UserEmail);
        var role = await roleManager.FindByNameAsync(command.RoleName)
            ?? throw new NotFoundException(nameof(IdentityRole), command.RoleName);
        
        await userManager.AddToRoleAsync(user, role.Name!);
        return Unit.Value;
    }
}