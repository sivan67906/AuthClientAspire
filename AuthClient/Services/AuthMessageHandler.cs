using System.Net.Http.Headers;
using System.Text.Json;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace AuthClient.Services;

public sealed class AuthMessageHandler : DelegatingHandler
{
    private readonly TokenStorage _storage;
    private readonly NavigationManager _nav;
    private readonly AuthApi _auth;
    private readonly AuthState _state;

    public AuthMessageHandler(TokenStorage storage, NavigationManager nav, AuthApi auth, AuthState state)
    {
        _storage = storage; _nav = nav; _auth = auth; _state = state;
        InnerHandler = new HttpClientHandler();
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _storage.GetAccessTokenAsync();
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            // try refresh once
            var refresh = await _storage.GetRefreshTokenAsync();
            if (!string.IsNullOrEmpty(refresh))
            {
                try
                {
                    var newTokens = await _auth.RefreshAsync(refresh);
                    await _state.SetTokensAsync(newTokens);
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newTokens.AccessToken);
                    response.Dispose();
                    return await base.SendAsync(request, cancellationToken);
                }
                catch
                {
                    await _state.LogoutAsync();
                    _nav.NavigateTo("login");
                }
            }
        }

        return response;
    }
}