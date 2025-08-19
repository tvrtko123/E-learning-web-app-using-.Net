using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

public class RoleService
{
    private readonly AuthenticationStateProvider _authenticationStateProvider;

    public RoleService(AuthenticationStateProvider authenticationStateProvider)
    {
        _authenticationStateProvider = authenticationStateProvider;
    }

    public async Task<bool> UserHasRoleAsync(string role)
    {
        var state = await _authenticationStateProvider.GetAuthenticationStateAsync();
        var userClaims = state.User.Claims;

        return userClaims.Any(c => c.Type == ClaimTypes.Role && c.Value == role);
    }
}