using AuthClient;
using System.Net.Http.Headers;
using AuthClient.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization;

Console.WriteLine("WASM Program start");
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBase = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:10739";

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBase) });

builder.Services.AddOptions();
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<TokenStorage>();
builder.Services.AddScoped<AuthState>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<AuthState>());
builder.Services.AddScoped<AuthMessageHandler>();
builder.Services.AddScoped(sp => {
    var http = new HttpClient(sp.GetRequiredService<AuthMessageHandler>()) { BaseAddress = new Uri(apiBase) };
    http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    return http;
});

builder.Services.AddScoped<AuthApi>();
builder.Services.AddScoped<UserApi>();

await builder.Build().RunAsync();