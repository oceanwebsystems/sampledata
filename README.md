# OceanWebSystems.SampleData

A collection of .NET libraries for working with sample demographic data, starting with a Scottish population dataset.

The solution provides a reusable data access layer, a SQLite implementation, and a pre-built Scottish dataset distributed as a NuGet package. It is intended to make realistic, relational sample data easy to include in development, testing and demonstration environments without requiring a separate database server.

## Packages

The solution is split into three packages:

| Package                               | Description                                                                               |
| ------------------------------------- | ----------------------------------------------------------------------------------------- |
| `OceanWebSystems.SampleData.Core`     | Core abstractions and shared functionality used by the sample data providers.             |
| `OceanWebSystems.SampleData.Sqlite`   | SQLite-based implementation for accessing sample data.                                    |
| `OceanWebSystems.SampleData.Scotland` | Scottish demographic sample data, distributed as an embedded, compressed SQLite database. |

The separation allows the shared functionality, database implementation and individual datasets to evolve independently.

## Scottish sample data

`OceanWebSystems.SampleData.Scotland` provides a ready-to-use SQLite database containing a one-million-person sample selected from the Scottish demographic dataset.

The selection is random but repeatable for the same selection criteria. Original identifiers and relationships are retained, and only addresses referenced by the selected people are included.

The database includes the following areas of information:

- People
- Addresses
- GP practices
- Council areas
- Health and Social Care Partnerships (HSCPs)
- Health boards

The dataset includes both living and deceased people and retains the relationships between the records.

The SQLite database is compressed and embedded in the NuGet package. It is extracted to the local application data cache when required, avoiding the need to distribute or manually configure a separate database file.

## Getting started

Install the Scotland package from NuGet:

```
dotnet add package OceanWebSystems.SampleData.Scotland
```

Register the Scotland sample data services with your application's dependency injection container:

```
builder.Services.AddScotlandSampleData();
```

The package takes care of providing the embedded SQLite database and registering the SQLite-based provider.

## Building the solution

The repository contains the following solution:

`OceanWebSystems.SampleData.slnx`

The solution includes the package projects and the builder used to generate the SQLite database.

### Requirements

- .NET SDK compatible with the solution's target frameworks
- SQL Server access to the source demographic database when rebuilding the dataset

### Building the packages

Build the solution from the repository root:

```
dotnet build OceanWebSystems.SampleData.slnx
```

### Rebuilding the Scottish dataset

The `OceanWebSystems.SampleData.Builder` project exports the source demographic data into the SQLite database used by the Scotland package.

The builder reads from SQL Server using Windows Integrated Authentication. Configure the source connection string using the `DEMOGRAPHICS_SQLSERVER_CONNECTION` environment variable.

For example, in PowerShell:

```
$env:DEMOGRAPHICS_SQLSERVER_CONNECTION = "Server=.;Database=Demographics;Integrated Security=True;TrustServerCertificate=True"
```

Run the builder:

```
dotnet run --project src/OceanWebSystems.SampleData.Builder
```

The generated database is then used by the Scotland package.

## Repository structure

```
OceanWebSystems.SampleData/
│
├── src/
│   ├── OceanWebSystems.SampleData.Core/
│   ├── OceanWebSystems.SampleData.Sqlite/
│   ├── OceanWebSystems.SampleData.Scotland/
│   │   └── Data/
│   │       └── demographics-scotland.db.gz
│   └── OceanWebSystems.SampleData.Builder/
│
├── assets/
│
├── OceanWebSystems.SampleData.slnx
└── README.md
```

## Contributing

Contributions and suggestions are welcome.

When changing the dataset or its schema, ensure that the builder, SQLite implementation and Scotland package remain consistent.

The database is stored in the repository using Git Large File Storage (Git LFS). Make sure Git LFS is installed and enabled before working with the repository.

## Licence

See the repository licence for terms governing use and distribution of the code and sample data.
