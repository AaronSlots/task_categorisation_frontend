namespace TaskCategorisation.App;

/// <summary>
/// Deployment-specific values. Copy them from the Bicep deployment outputs (entraClientId, entraApiScope,
/// entraTenantId, functionUrl). Add the redirect URI "msal{ClientId}://auth" to the client app registration for Android.
/// </summary>
public static class AuthSettings
{
    public const string TenantId = "<tenant-id>";
    public const string ClientId = "<entraClientId deployment output>";
    public const string ApiScope = "<entraApiScope deployment output>";
    public const string ApiBaseUrl = "https://<function-app-hostname>/";

    public static string Authority => $"https://login.microsoftonline.com/{TenantId}";

#if ANDROID
    public static string RedirectUri => $"msal{ClientId}://auth";
#else
    public static string RedirectUri => "http://localhost";
#endif
}
