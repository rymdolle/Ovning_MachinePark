using MachinePark.Client.Interfaces;
using MachinePark.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddTransient<TokenProvider>();
builder.Services.AddTransient<TokenRefreshHandler>();

builder.Services.AddHttpClient<IMachineApiService, MachineApiService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!);
})
.AddHttpMessageHandler<TokenProvider>()
.AddHttpMessageHandler<TokenRefreshHandler>();

// Named client pointing at the host origin for /auth/me
builder.Services.AddHttpClient("Host", client =>
{
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
});

builder.Services.AddSingleton<AuthenticationStateProvider, StateProvider>();
builder.Services.AddSingleton<AuthService>();
builder.Services.AddSingleton<TokenService>();

var host = builder.Build();

// Hydrate auth state from the HttpOnly cookie before the app renders
var tokenService = host.Services.GetRequiredService<TokenService>();
await tokenService.InitializeAsync();

await host.RunAsync();
