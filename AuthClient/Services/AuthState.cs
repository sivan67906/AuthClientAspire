using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Components.Authorization;

namespace AuthClient.Services;

public sealed class AuthState : AuthenticationStateProvider
{
    private readonly TokenStorage _storage;
    private readonly JwtSecurityTokenHandler _handler = new();

    public AuthState(TokenStorage storage) { _storage = storage; }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _storage.GetAccessTokenAsync();
        if (string.IsNullOrWhiteSpace(token))
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

        var jwt = _handler.ReadJwtToken(token);
        var identity = new ClaimsIdentity(jwt.Claims, "jwt");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    public async Task SetTokensAsync(Models.TokenResponse tokens)
    {
        await _storage.SetAccessTokenAsync(tokens.AccessToken);
        await _storage.SetRefreshTokenAsync(tokens.RefreshToken);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task LogoutAsync()
    {
        await _storage.RemoveAsync("access_token");
        await _storage.RemoveAsync("refresh_token");
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}