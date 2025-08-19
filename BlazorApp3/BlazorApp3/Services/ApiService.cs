using BlazorApp3.Models;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<User> GetCurrentUserAsync()
    {
        // Fetch the current authenticated user from the API
        var response = await _httpClient.GetAsync("api/user/current");
        return await response.Content.ReadFromJsonAsync<User>();
    }

    public async Task<User> AuthenticateUserAsync(string username, string password)
    {
        // Send a POST request to authenticate the user
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", new { username, password });
        return await response.Content.ReadFromJsonAsync<User>();
    }
}
