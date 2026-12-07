using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using TaskCategorisation.Shared.Auth;

namespace TaskCategorisation.Web;

/// <summary>Bridges the shared components to Blazor WebAssembly's MSAL-based authentication.</summary>
public sealed class MsalAuthService(
    IAccessTokenProvider tokenProvider,
    AuthenticationStateProvider stateProvider,
    NavigationManager navigation) : IAuthService
{
    public async Task<string?> GetUserNameAsync()
    {
        var user = (await stateProvider.GetAuthenticationStateAsync()).User;
        return user.Identity?.IsAuthenticated == true ? user.Identity.Name ?? user.FindFirst("preferred_username")?.Value ?? "Signed in" : null;
    }

    public async Task<string?> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        var result = await tokenProvider.RequestAccessToken();
        return result.TryGetToken(out var token) ? token.Value : null;
    }

    public Task SignInAsync()
    {
        navigation.NavigateToLogin("authentication/login");
        return Task.CompletedTask;
    }

    public Task SignOutAsync()
    {
        navigation.NavigateToLogout("authentication/logout");
        return Task.CompletedTask;
    }
}
