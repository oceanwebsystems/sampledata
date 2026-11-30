# OceanWebSystems.SampleData.Sqlite

SQLite implementation of the OceanWeb Systems sample data provider interfaces.

This package provides `SqliteSampleDataProvider`, which reads sample data from an existing SQLite database file. It does not include the Scottish dataset itself.

## Installation

```powershell
dotnet add package OceanWebSystems.SampleData.Sqlite
```

The package depends on `OceanWebSystems.SampleData.Core`.

## Usage

Create a provider using the path to your SQLite database:

```csharp
using OceanWebSystems.SampleData.Sqlite;

var sampleData = new SqliteSampleDataProvider(
    databasePath: @"C:\Data\demographics-scotland.db");

var person = await sampleData.GetPersonAsync(12345);

var people = await sampleData.GetRandomPeopleAsync(
    count: 10,
    seed: 1234);
```

The database must have the schema expected by this provider. The Scottish dataset package supplies a compatible database and provides a simpler registration method; see `OceanWebSystems.SampleData.Scotland`.

## Random selection

Random-selection methods take an explicit seed. The same seed, criteria, dataset and selection algorithm produce the same results in the same order. A different seed produces a different selection.

For people, deceased records are excluded by default. Set `includeDeceased: true` to include them.

## Database access

The provider opens SQLite connections as required and accesses the supplied database in read-only mode. The database file must therefore exist and be readable by the application.

## Data

This package contains the SQLite provider implementation, not a dataset. Any data supplied to it remains subject to the terms and intended use of that dataset.
