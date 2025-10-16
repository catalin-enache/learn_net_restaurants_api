namespace Restaurants.Application.User;

public interface ICurrentUser
{
}

public record CurrentUser(
    string Id,
    string Email,
    IEnumerable<string> Roles) : ICurrentUser
{
    public bool IsInRole(string role) => Roles.Contains(role);
}
