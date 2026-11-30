
using Microsoft.Extensions.DependencyInjection;
using OceanWebSystems.SampleData.Core.Data;
using OceanWebSystems.SampleData.Scotland.DependencyInjection;

var services = new ServiceCollection();
services.AddScotlandSampleData();

using var provider = services.BuildServiceProvider();

var sampleData = provider.GetRequiredService<ISampleDataProvider>();

// Random person
var person = await sampleData.GetRandomPersonAsync(
    seed: 12345,
    includeDeceased: false);

if (person is null)
{
    Console.WriteLine("No person found.");
    return;
}

Console.WriteLine("RANDOM PERSON");
Console.WriteLine($"{person.Title} {person.GivenName} {person.FamilyName}");
Console.WriteLine($"Date of birth: {person.DateOfBirth:d}");
Console.WriteLine($"CHI: {person.ChiNumber}");

// Multiple people
var people = await sampleData.GetRandomPeopleAsync(
    count: 5,
    seed: 12345,
    includeDeceased: false);

Console.WriteLine($"\nRetrieved {people.Count} people");

// Random address
var address = await sampleData.GetRandomAddressAsync(seed: 12345);

if (address is null)
{
    Console.WriteLine("No address found.");
    return;
}

Console.WriteLine("\nRANDOM ADDRESS");
Console.WriteLine($"{address.AddressLine1}");
Console.WriteLine($"{address.Postcode}");

// Reference data
var councilAreas = await sampleData.GetCouncilAreasAsync();

Console.WriteLine($"\nCouncil areas: {councilAreas.Count}");
