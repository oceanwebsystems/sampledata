using Microsoft.Extensions.DependencyInjection;
using OceanWebSystems.SampleData.Core.Data;
using OceanWebSystems.SampleData.Scotland.Database;
using OceanWebSystems.SampleData.Sqlite;

namespace OceanWebSystems.SampleData.Scotland.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddScotlandSampleData(
        this IServiceCollection services)
    {
        var databasePath = DatabaseExtractor.ExtractAsync()
            .GetAwaiter()
            .GetResult();

        services.AddSingleton<ISampleDataProvider>(
            _ => new SqliteSampleDataProvider(databasePath));

        return services;
    }
}