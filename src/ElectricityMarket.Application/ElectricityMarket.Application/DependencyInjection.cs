using ElectricityMarket.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace ElectricityMarket.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddScoped<ICreateTimeSeries, CreateTimeSeries>();
        services.AddScoped<IUpdateTimeSeries, UpdateTimeSeries>();
        services.AddScoped<IDeleteTimeSeries, DeleteTimeSeries>();
        services.AddScoped<IGetTimeSeries, GetTimeSeries>();
        services.AddScoped<IGetTimeSeriesById, GetTimeSeriesById>();
        return services;
    }
}
