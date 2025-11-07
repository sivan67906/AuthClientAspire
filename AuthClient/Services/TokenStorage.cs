using Microsoft.JSInterop;

namespace AuthClient.Services;

public sealed class TokenStorage
{
    private readonly IJSRuntime _js;
    public TokenStorage(IJSRuntime js) { _js = js; }

    public ValueTask SetAsync(string key, string value) => _js.InvokeVoidAsync("localStorage.setItem", key, value);
    public async Task<string?> GetAsync(string key) => await _js.InvokeAsync<string?>("localStorage.getItem", key);
    public ValueTask RemoveAsync(string key) => _js.InvokeVoidAsync("localStorage.removeItem", key);

    public Task SetAccessTokenAsync(string token) => SetAsync("access_token", token).AsTask();
    public Task SetRefreshTokenAsync(string token) => SetAsync("refresh_token", token).AsTask();
    public Task<string?> GetAccessTokenAsync() => GetAsync("access_token");
    public Task<string?> GetRefreshTokenAsync() => GetAsync("refresh_token");
}