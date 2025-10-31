using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Restaurants.Application.Users;

public interface IUserContext
{
    CurrentUser? GetCurrentUser();
}

public class UserContext(IHttpContextAccessor contextAccessor) : IUserContext
{
    public CurrentUser? GetCurrentUser()
    {
        var user = contextAccessor.HttpContext?.User;
        if (user == null)
        {
            throw new InvalidOperationException("No HttpContext or User available");
        }
        if (user.Identity == null || !user.Identity.IsAuthenticated)
        {
            return null;
        }

        var userId = user.FindFirst(claim => claim.Type == ClaimTypes.NameIdentifier)!.Value;
        var email = user.FindFirst(claim => claim.Type == ClaimTypes.Email)!.Value;
        var roles = user.Claims.Where(claim => claim.Type == ClaimTypes.Role).Select(c => c.Value);
        var nationality = user.FindFirst(claim => claim.Type == "Nationality")?.Value;
        var dateOfBirthString = user.FindFirst(claim => claim.Type == "DateOfBirth")?.Value;
        var dateOfBirth = dateOfBirthString == null
            ? (DateOnly?)null
            : DateOnly.ParseExact(dateOfBirthString, "yyyy-MM-dd");
        
        
        return new CurrentUser(userId, email, roles, nationality, dateOfBirth);
    }
}