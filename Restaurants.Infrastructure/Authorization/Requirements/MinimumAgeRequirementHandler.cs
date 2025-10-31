using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Users;

namespace Restaurants.Infrastructure.Authorization.Requirements;

public class MinimumAgeRequirementHandler(
    ILogger<MinimumAgeRequirementHandler> logger,
    IUserContext userContext) : AuthorizationHandler<MinimumAgeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        MinimumAgeRequirement requirement)
    {
        var currentUser = userContext.GetCurrentUser();
        logger.LogInformation("Evaluating minimum age requirement of {MinimumAge} for user {UserEmail} having DoB {DoB}", requirement.MinimumAge, currentUser?.Email, currentUser?.DateOfBirth);
        
        if (currentUser?.DateOfBirth == null)
        {
            logger.LogInformation("No authenticated user or Date of Birth not provided");
            context.Fail();
            return Task.CompletedTask;
        }
        
        if (currentUser.DateOfBirth?.AddYears(requirement.MinimumAge) < DateOnly.FromDateTime(DateTime.Today))
        {
            logger.LogInformation("User {UserEmail} meets the minimum age requirement of {MinimumAge}", currentUser.Email, requirement.MinimumAge);
            context.Succeed(requirement);
        }
        else
        {
            logger.LogInformation("User {UserEmail} does not meet the minimum age requirement of {MinimumAge}", currentUser?.Email, requirement.MinimumAge);
            context.Fail();
        }
        return Task.CompletedTask;
    }
}