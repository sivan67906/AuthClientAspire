using System.Net.Http.Json;
using AuthClient.Models;

namespace AuthClient.Services;

public sealed class UserApi
{
    private readonly HttpClient _http;
    public UserApi(HttpClient http) { _http = http; }

    public Task<ProfileDto?> GetMeAsync() => _http.GetFromJsonAsync<ProfileDto>("/api/users/me");
    public Task<IReadOnlyList<AddressDto>?> GetAddressesAsync() => _http.GetFromJsonAsync<IReadOnlyList<AddressDto>>("/api/users/addresses");
    public async Task<Guid> CreateAddressAsync(AddressRequest req)
    {
        var resp = await _http.PostAsJsonAsync("/api/users/addresses", req);
        resp.EnsureSuccessStatusCode();
        var created = await resp.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        if (created is not null && created.TryGetValue("Id", out var idObj) && Guid.TryParse(idObj.ToString(), out var id))
            return id;
        throw new InvalidOperationException("Unable to parse created id");
    }
    public Task<HttpResponseMessage> DeleteAddressAsync(Guid id) => _http.DeleteAsync($"/api/users/addresses/{id}");
}