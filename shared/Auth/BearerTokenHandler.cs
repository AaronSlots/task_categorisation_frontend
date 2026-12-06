using System.Net.Http.Headers;

namespace TaskCategorisation.Shared.Auth;

/// <summary>Adds the signed-in user's access token to API requests.</summary>
public sealed class BearerTokenHandler(IAuthService auth) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await auth.GetAccessTokenAsync(cancellationToken)
            ?? throw new InvalidOperationException("Sign in to call the API.");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await base.SendAsync(request, cancellationToken);
    }
}
