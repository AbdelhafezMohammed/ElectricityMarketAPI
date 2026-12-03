# Electricity Market API

A REST API for managing electricity market time series. It supports creating, reading, updating, and deleting time series, with optional filtering by bidding zone and time interval.

## Tech stack

- **.NET 10** and **ASP.NET Core Web API**
- **Entity Framework Core 10** with SQL Server
- **EF Core InMemory** provider available for local use
- **MSTest** and **Moq** for unit test examples
- **OpenAPI** for API documentation in development

The solution is organized into four projects:

- **API** — HTTP endpoints and application startup
- **Application** — use cases, request validation, and DTOs
- **Domain** — entities and repository interfaces
- **Infrastructure** — EF Core, database configuration, migrations, and repositories

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server running locally or on an accessible server
- EF Core CLI tools, version 10

Install the EF Core CLI if needed:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
```

If it is already installed, update it to version 10:

```powershell
dotnet tool update --global dotnet-ef --version 10.0.0
```

Verify the installation:

```powershell
dotnet ef --version
```

## Configure the database

The default connection string is in:

`src/ElectricityMarket.Api/ElectricityMarket.Api/appsettings.json`

It connects to a local SQL Server database named `ElectricityTimeSeries` using Windows authentication:

```json
{
  "ConnectionStrings": {
    "ElectricityTimeSeriesDatabase": "Server=localhost;Database=ElectricityTimeSeries;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

Change the server or authentication settings if your SQL Server setup differs.

## Build and run

Run these commands from the repository root.

### 1. Restore and build

```powershell
dotnet restore ElectricityMarket.slnx
dotnet build ElectricityMarket.slnx
```

### 2. Apply migrations

```powershell
dotnet ef database update `
  --project src/ElectricityMarket.Infrastructure/ElectricityMarket.Infrastructure `
  --startup-project src/ElectricityMarket.Api/ElectricityMarket.Api `
  --context ElectricityContext
```



### 3. Run the API

```powershell
dotnet run `
  --project src/ElectricityMarket.Api/ElectricityMarket.Api `
  --launch-profile https
```

The API is available at:

- HTTPS: `https://localhost:7292`
- Development OpenAPI document: `https://localhost:7292/openapi/v1.json`


## API endpoints

| Method | Route | Description |
| --- | --- | --- |
| `POST` | `/api/TimeSeries` | Create a time series |
| `GET` | `/api/TimeSeries` | Get all time series |
| `GET` | `/api/TimeSeries/{id}` | Get a time series by ID |
| `PUT` | `/api/TimeSeries/{id}` | Update a time series |
| `DELETE` | `/api/TimeSeries/{id}` | Delete a time series |
