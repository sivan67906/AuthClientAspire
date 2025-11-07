using System.Net.Http.Json;
using AuthClient.Models;

namespace AuthClient.Services;

public sealed class AuthApi
{
    private readonly HttpClient _http;
    public AuthApi(HttpClient http) { _http = http; }

    public Task<HttpResponseMessage> RegisterAsync(RegisterRequest req) => _http.PostAsJsonAsync("/api/auth/register", req);
    public async Task<TokenResponse> LoginAsync(LoginRequest req)
        => await (await _http.PostAsJsonAsync("/api/auth/login", req)).Content.ReadFromJsonAsync<TokenResponse>()
           ?? throw new InvalidOperationException("No token payload");

    public async Task<TokenResponse> RefreshAsync(string refreshToken)
        => await (await _http.PostAsJsonAsync("/api/auth/refresh", refreshToken)).Content.ReadFromJsonAsync<TokenResponse>()
           ?? throw new InvalidOperationException("No refresh payload");

    public Task<HttpResponseMessage> RevokeAsync() => _http.PostAsync("/api/auth/revoke", null);
}