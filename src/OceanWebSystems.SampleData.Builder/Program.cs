using OceanWebSystems.SampleData.Builder;

var connectionString =
    Environment.GetEnvironmentVariable("DEMOGRAPHICS_SQLSERVER_CONNECTION");

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("Set the DEMOGRAPHICS_SQLSERVER_CONNECTION environment variable.");
    return;
}

var outputPath = args.Length > 0
    ? Path.GetFullPath(args[0])
    : Path.Combine(Environment.CurrentDirectory, "demographics-scotland.db");

var builder = new DatabaseBuilder(connectionString, outputPath);

await builder.BuildAsync();
