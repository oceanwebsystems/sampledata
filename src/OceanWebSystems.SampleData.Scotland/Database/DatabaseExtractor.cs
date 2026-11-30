
using System.IO.Compression;
using System.Reflection;

namespace OceanWebSystems.SampleData.Scotland.Database;

internal static class DatabaseExtractor
{
    private const string ResourceName =
        "OceanWebSystems.SampleData.Scotland.Data.demographics-scotland.db.gz";

    public static async Task<string> ExtractAsync(
        CancellationToken cancellationToken = default)
    {
        var assembly = Assembly.GetExecutingAssembly();

        var version = assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
            ?? assembly.GetName().Version?.ToString()
            ?? "1.0.0";

        var cacheDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "OceanWebSystems",
            "SampleData",
            "Scotland",
            version);

        Directory.CreateDirectory(cacheDirectory);

        var databasePath = Path.Combine(
            cacheDirectory,
            "demographics-scotland.db");

        if (File.Exists(databasePath))
            return databasePath;

        // Each process gets its own temporary file.
        var temporaryPath = databasePath + $".{Guid.NewGuid():N}.tmp";

        try
        {
            await using var resourceStream =
                assembly.GetManifestResourceStream(ResourceName)
                ?? throw new InvalidOperationException(
                    $"Embedded database resource '{ResourceName}' was not found.");

            await using var gzipStream = new GZipStream(
                resourceStream,
                CompressionMode.Decompress);

            await using (var outputStream = File.Create(temporaryPath))
            {
                await gzipStream.CopyToAsync(
                    outputStream,
                    cancellationToken);
            }

            // Only publish the database once extraction is complete.
            File.Move(temporaryPath, databasePath, overwrite: true);

            return databasePath;
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }
}
