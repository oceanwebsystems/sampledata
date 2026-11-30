# OceanWebSystems.SampleData.Scotland

A ready-to-use sample data provider containing a synthetic Scottish demographic dataset.

The package includes a compressed SQLite database and registers an `ISampleDataProvider` implementation for use in .NET applications.

## Installation

```powershell
dotnet add package OceanWebSystems.SampleData.Scotland
```

The package brings in the Core and SQLite dependencies.

## Getting started

Register the Scottish sample data provider with dependency injection:

```csharp
using OceanWebSystems.SampleData.Core.Data;
using OceanWebSystems.SampleData.Scotland.DependencyInjection;

var services = new ServiceCollection();

services.AddScotlandSampleData();

using var serviceProvider = services.BuildServiceProvider();

var sampleData = serviceProvider.GetRequiredService<ISampleDataProvider>();
```

`AddScotlandSampleData()` extracts the bundled database to the current user's local application data cache when required, then registers the provider.

In an ASP.NET Core application, call the registration method on the application's service collection and inject `ISampleDataProvider` into your services.

## Retrieve a person

Retrieve a person by their original dataset ID:

```csharp
var person = await sampleData.GetPersonAsync(12345);

if (person is not null)
{
    Console.WriteLine($"{person.GivenName} {person.FamilyName}");
}
```

## Select random people

Random selection uses an explicit seed so that results can be repeated:

```csharp
var people = await sampleData.GetRandomPeopleAsync(
    count: 10,
    seed: 1234);
```

The same seed, criteria, dataset version and selection algorithm produce the same selection in the same order. Change the seed to obtain a different selection.

Deceased people are excluded by default. To include them:

```csharp
var peopleIncludingDeceased = await sampleData.GetRandomPeopleAsync(
    count: 10,
    seed: 1234,
    includeDeceased: true);
```

A single random person can also be selected:

```csharp
var person = await sampleData.GetRandomPersonAsync(seed: 1234);
```

## Retrieve an address

```csharp
var address = await sampleData.GetAddressAsync(123);

var addresses = await sampleData.GetRandomAddressesAsync(
    count: 10,
    seed: 5678);
```

You can also select a single random address:

```csharp
var address = await sampleData.GetRandomAddressAsync(seed: 5678);
```

## Reference data

The provider also exposes practices and Scottish reference data:

```csharp
var practices = await sampleData.GetPracticesAsync();
var councilAreas = await sampleData.GetCouncilAreasAsync();
var hscps = await sampleData.GetHscpsAsync();
var healthBoards = await sampleData.GetHealthBoardsAsync();
```

Retrieve an individual practice by ID:

```csharp
var practice = await sampleData.GetPracticeAsync(123);
```

## Dataset

The package currently contains a sample of 1,000,000 people, with the related addresses required by those records, alongside the reference tables for practices, council areas, HSCPs and health boards.

Original source identifiers are retained, including the IDs and identifier fields present in the dataset. The sample is selected from the source dataset; person IDs are therefore not necessarily consecutive.

## Important: synthetic data only

The data is synthetic and is provided solely for software development, testing, demonstrations and other non-production purposes.

Do not use it to identify real people, make decisions about individuals, support clinical activity, or populate production systems. Identifier fields such as CHI, NHS and National Insurance numbers are included as sample data fields; their presence does not make the records suitable for real-world use.

## Requirements

- A .NET application compatible with the package's target framework.
- Permission for the application to write to the current user's local application data directory the first time the database is extracted.

## Related packages

- `OceanWebSystems.SampleData.Core` – shared models and interfaces.
- `OceanWebSystems.SampleData.Sqlite` – SQLite provider implementation.
