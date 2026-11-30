# OceanWebSystems.SampleData.Core

Core models and interfaces for OceanWeb Systems sample data providers.

This package defines the common data models and provider interfaces used by the OceanWeb Systems sample data packages. It does not depend on SQLite or include a dataset.

## Installation

```powershell
dotnet add package OceanWebSystems.SampleData.Core
```

## What's included

The package provides models for:

- `Person`
- `Address`
- `Practice`
- `CouncilArea`
- `Hscp`
- `HealthBoard`

It also defines the data-source interfaces:

- `IPersonDataSource`
- `IAddressDataSource`
- `IReferenceDataSource`
- `ISampleDataProvider`

`ISampleDataProvider` combines the person, address and reference-data interfaces.

## Using the interfaces

A provider can be injected through `ISampleDataProvider`:

```csharp
using OceanWebSystems.SampleData.Core.Data;

public sealed class ExampleService(ISampleDataProvider sampleData)
{
    public Task<Person?> GetPersonAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return sampleData.GetPersonAsync(id, cancellationToken);
    }
}
```

Add a provider implementation to your application separately. For the supplied Scottish dataset and SQLite implementation, see `OceanWebSystems.SampleData.Scotland`.

## Random selection and repeatability

Random-selection methods accept an explicit integer seed. Given the same dataset version, criteria and seed, the provider is designed to return the same selection in the same order. Use a different seed to obtain a different selection.

## License and data

This package contains interfaces and models only; it does not contain demographic data. Refer to the documentation and licence terms of the dataset package you use.
