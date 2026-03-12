using MachinePark.Client.Interfaces;
using MachinePark.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();

builder.Services.AddSingleton<TokenProvider>();

builder.Services.AddHttpClient<IMachineApiService, MachineApiService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!);
}).AddHttpMessageHandler<TokenProvider>();

builder.Services.AddHttpClient("Auth", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["IdentityBaseUrl"]!);
});

builder.Services.AddSingleton<AuthenticationStateProvider, StateProvider>();
builder.Services.AddSingleton<AuthService>();

await builder.Build().RunAsync();
