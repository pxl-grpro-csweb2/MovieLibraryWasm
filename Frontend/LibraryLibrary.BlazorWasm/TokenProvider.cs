using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using System.Net.Http.Headers;

public class TokenProvider
{
    private readonly IAccessTokenProvider _tokenProvider;

    public TokenProvider(IAccessTokenProvider tokenProvider)
    {
        _tokenProvider = tokenProvider;
    }

    // Tries to get the current access token and attaches it to the HttpClient.
    // If no token is available (user not logged in), no header is set.
    public async Task AttachTokenIfAvailableAsync(HttpClient client)
    {
        var result = await _tokenProvider.RequestAccessToken();

        client.DefaultRequestHeaders.Authorization = result.TryGetToken(out var token)
            ? new AuthenticationHeaderValue("Bearer", token.Value)
            : null;
    }
}