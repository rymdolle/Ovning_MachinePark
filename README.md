# MachinePark

A .NET application for managing machines, built with ASP.NET Core and Blazor WebAssembly.

## Project Structure

- **MachinePark.Api**
  - REST API backend
- **MachinePark.Client**
  - Blazor WebAssembly client
- **MachinePark.Host** 
  - Blazor server host
- **MachinePark.Application**
  - Application logic layer
- **MachinePark.Domain**
  - Domain models
- **MachinePark.Infrastructure**
  - Data access and infrastructure

## Requirements

- .NET 10.0 SDK

## Running

### API
```bash
dotnet run --project src/MachinePark.Api
```

### Host (Blazor)
```bash
dotnet run --project MachinePark.Host
```
