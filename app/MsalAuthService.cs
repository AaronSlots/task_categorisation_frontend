using Microsoft.Identity.Client;
using TaskCategorisation.Shared.Auth;

namespace TaskCategorisation.App;

/// <summary>Microsoft Entra sign-in for the MAUI app using MSAL.NET and the system browser. Tokens are kept in memory only.</summary>
public sealed class MsalAuthService : IAuthService
{
    private static readonly string[] Scopes = [AuthSettings.ApiScope];

    private readonly IPublicClientApplication _app = PublicClientApplicationBuilder
        .Create(AuthSettings.ClientId)
        .WithAuthority(AuthSettings.Authority)
        .WithRedirectUri(AuthSettings.RedirectUri)
        .Build();

    private AuthenticationResult? _result;

    public async Task<string?> GetUserNameAsync()
    {
        var accounts = await _app.GetAccountsAsync();
        return accounts.FirstOrDefault()?.Username;
    }

    public async Task<string?> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        var account = (await _app.GetAccountsAsync()).FirstOrDefault();
        if (account is null)
        {
            return null;
        }

        try
        {
            _result = await _app.AcquireTokenSilent(Scopes, account).ExecuteAsync(cancellationToken);
            return _result.AccessToken;
        }
        catch (MsalUiRequiredException)
        {
            return null;
        }
    }

    public async Task SignInAsync()
    {
        var builder = _app.AcquireTokenInteractive(Scopes).WithUseEmbeddedWebView(false);
#if ANDROID
        builder = builder.WithParentActivityOrWindow(Microsoft.Maui.ApplicationModel.Platform.CurrentActivity);
#endif
        _result = await builder.ExecuteAsync();
    }

    public async Task SignOutAsync()
    {
        foreach (var account in await _app.GetAccountsAsync())
        {
            await _app.RemoveAsync(account);
        }

        _result = null;
    }
}
