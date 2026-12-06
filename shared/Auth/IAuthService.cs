namespace TaskCategorisation.Shared.Auth;

/// <summary>Platform-specific Microsoft Entra sign-in used by the shared components and the API client.</summary>
public interface IAuthService
{
    /// <summary>The signed-in user's display name, or null when signed out.</summary>
    Task<string?> GetUserNameAsync();

    /// <summary>Acquires an access token for the API without prompting, or null when the user must sign in.</summary>
    Task<string?> GetAccessTokenAsync(CancellationToken cancellationToken = default);

    Task SignInAsync();

    Task SignOutAsync();
}
