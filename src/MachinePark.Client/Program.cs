using MachinePark.Application.Services;
using MachinePark.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped<IMachineService, MachineService>();

await builder.Build().RunAsync();
