using ElectricityMarket.Domain.Interfaces;
using ElectricityMarket.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ElectricityMarket.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInMemoryDatabase(
        this IServiceCollection services,
        string databaseName = "ElectricityMarket")
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddDbContext<ElectricityContext>(options =>
            options.UseInMemoryDatabase(databaseName));

        return services;
    }

    public static IServiceCollection AddSqlServerDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration["ConnectionStrings:ElectricityTimeSeriesDatabase"];
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'ElectricityTimeSeriesDatabase' is not configured.");
        }

        services.AddDbContext<ElectricityContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<ITimeSeriesRepository, TimeSeriesRepository>();
        return services;
    }
}
