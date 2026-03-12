using MachinePark.Client.Interfaces;
using MachinePark.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddSingleton<TokenProvider>();

builder.Services.AddHttpClient<IMachineApiService, MachineApiService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!);
}).AddHttpMessageHandler<TokenProvider>();

// Named client pointing at the host origin for /auth/me
builder.Services.AddHttpClient("Host", client =>
{
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
});

builder.Services.AddSingleton<AuthenticationStateProvider, StateProvider>();
builder.Services.AddSingleton<AuthService>();

var host = builder.Build();

// Hydrate auth state from the HttpOnly cookie before the app renders
var authService = host.Services.GetRequiredService<AuthService>();
await authService.InitializeAsync();

await host.RunAsync();
