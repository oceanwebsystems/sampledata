using Microsoft.Extensions.DependencyInjection;
using OceanWebSystems.SampleData.Core.Data;
using OceanWebSystems.SampleData.Scotland.DependencyInjection;
using OceanWebSystems.SampleData.Sqlite;

if (args.Length == 0)
{
    Console.WriteLine("Usage: OceanWebSystems.SampleData.TestHarness <database-path>");
    return;
}

var databasePath = Path.GetFullPath(args[0]);

if (!File.Exists(databasePath))
{
    Console.WriteLine($"Database not found: {databasePath}");
    return;
}

var provider = new SqliteSampleDataProvider(databasePath);

var failures = 0;

void Check(string description, bool passed)
{
    Console.WriteLine($"{(passed ? "PASS" : "FAIL")} {description}");

    if (!passed)
        failures++;
}

const int seed = 12345;
const int sampleCount = 10;

// People: repeatability
var people1 = await provider.GetRandomPeopleAsync(sampleCount, seed);
var people2 = await provider.GetRandomPeopleAsync(sampleCount, seed);

Check(
    "Random people are repeatable for the same seed",
    people1.Select(p => p.Id).SequenceEqual(people2.Select(p => p.Id)));

Check(
    "Default random people exclude deceased people",
    people1.All(p => p.IsDeceased != true));

// People: include deceased
var peopleIncludingDeceased1 =
    await provider.GetRandomPeopleAsync(sampleCount, seed, includeDeceased: true);

var peopleIncludingDeceased2 =
    await provider.GetRandomPeopleAsync(sampleCount, seed, includeDeceased: true);

Check(
    "Random people including deceased are repeatable",
    peopleIncludingDeceased1.Select(p => p.Id)
        .SequenceEqual(peopleIncludingDeceased2.Select(p => p.Id)));

// Single random person
var person1 = await provider.GetRandomPersonAsync(seed);
var person2 = await provider.GetRandomPersonAsync(seed);

Check(
    "Single random person is repeatable",
    person1?.Id == person2?.Id);

if (person1 is not null)
{
    var retrievedPerson = await provider.GetPersonAsync(person1.Id);

    Check(
        "Person can be retrieved by its original ID",
        retrievedPerson?.Id == person1.Id);

    if (person1.AddressId.HasValue)
    {
        var address = await provider.GetAddressAsync(person1.AddressId.Value);

        Check(
            "Person's address can be retrieved",
            address?.Id == person1.AddressId.Value);
    }
}

// Addresses: repeatability
var addresses1 = await provider.GetRandomAddressesAsync(sampleCount, seed);
var addresses2 = await provider.GetRandomAddressesAsync(sampleCount, seed);

Check(
    "Random addresses are repeatable for the same seed",
    addresses1.Select(a => a.Id).SequenceEqual(addresses2.Select(a => a.Id)));

var randomAddress1 = await provider.GetRandomAddressAsync(seed);
var randomAddress2 = await provider.GetRandomAddressAsync(seed);

Check(
    "Single random address is repeatable",
    randomAddress1?.Id == randomAddress2?.Id);

// Reference data
var practices = await provider.GetPracticesAsync();
var councilAreas = await provider.GetCouncilAreasAsync();
var hscps = await provider.GetHscpsAsync();
var healthBoards = await provider.GetHealthBoardsAsync();

Check("Practices are available", practices.Count > 0);
Check("Council areas are available", councilAreas.Count > 0);
Check("HSCPs are available", hscps.Count > 0);
Check("Health boards are available", healthBoards.Count > 0);

var peopleDifferentSeed =
    await provider.GetRandomPeopleAsync(sampleCount, seed + 1);

Check(
    "Different seeds produce different people selections",
    !people1.Select(p => p.Id)
        .SequenceEqual(peopleDifferentSeed.Select(p => p.Id)));

var addressesDifferentSeed =
    await provider.GetRandomAddressesAsync(sampleCount, seed + 1);

Check(
    "Different seeds produce different address selections",
    !addresses1.Select(a => a.Id)
        .SequenceEqual(addressesDifferentSeed.Select(a => a.Id)));

// Test the public Scotland package registration
var services = new ServiceCollection();

services.AddScotlandSampleData();

await using var serviceProvider = services.BuildServiceProvider();

var sampleData = serviceProvider.GetRequiredService<ISampleDataProvider>();

var scotlandPerson = await sampleData.GetRandomPersonAsync(seed);

Check(
    "Scotland package registers the sample data provider",
    scotlandPerson is not null);

var scotlandAddress = await sampleData.GetRandomAddressAsync(seed);

Check(
    "Scotland package provides address data",
    scotlandAddress is not null);

Console.WriteLine();
Console.WriteLine($"Tests completed. Failures: {failures}");
