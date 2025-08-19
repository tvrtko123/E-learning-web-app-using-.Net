using BlazorApp3.Models;

public interface IApiService
{
    Task<User> GetCurrentUserAsync();
    Task<User> AuthenticateUserAsync(string username, string password);
}
