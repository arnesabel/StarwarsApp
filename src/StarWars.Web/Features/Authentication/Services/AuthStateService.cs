using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace StarWars.Web.Features.Authentication.Services;

public class AuthStateService : AuthenticationStateProvider
{
    private readonly ProtectedSessionStorage _sessionStorage;
    private const string UserIdKey = "UserId";
    private const string UsernameKey = "Username";

    public AuthStateService(ProtectedSessionStorage sessionStorage)
    {
        _sessionStorage = sessionStorage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var userIdResult = await _sessionStorage.GetAsync<string>(UserIdKey);
            var usernameResult = await _sessionStorage.GetAsync<string>(UsernameKey);

            if (userIdResult.Success && usernameResult.Success && 
                !string.IsNullOrEmpty(userIdResult.Value) && 
                !string.IsNullOrEmpty(usernameResult.Value))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, userIdResult.Value),
                    new Claim(ClaimTypes.Name, usernameResult.Value)
                };

                var identity = new ClaimsIdentity(claims, "custom");
                var user = new ClaimsPrincipal(identity);

                return new AuthenticationState(user);
            }
        }
        catch (Exception)
        {
            // If session storage fails (e.g., during SSR), return unauthenticated
            // This is expected during server-side rendering
        }

        return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
    }

    public async Task LoginAsync(Guid userId, string username)
    {
        await _sessionStorage.SetAsync(UserIdKey, userId.ToString());
        await _sessionStorage.SetAsync(UsernameKey, username);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task LogoutAsync()
    {
        await _sessionStorage.DeleteAsync(UserIdKey);
        await _sessionStorage.DeleteAsync(UsernameKey);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
