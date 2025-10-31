namespace Restaurants.Application.Users;

public interface ICurrentUser
{
}

public record CurrentUser(
    string Id,
    string Email,
    IEnumerable<string> Roles,
    string? Nationality,
    DateOnly? DateOfBirth) : ICurrentUser
{
    public bool IsInRole(string role) => Roles.Contains(role);
}
