namespace OceanWebSystems.SampleData.Core.Models;

public sealed class Person
{
    public int Id { get; init; }

    public string? Title { get; init; }
    public string? GivenName { get; init; }
    public string? MiddleName { get; init; }
    public string? FamilyName { get; init; }

    public DateOnly? DateOfBirth { get; init; }
    public int? Sex { get; init; }

    public string? ChiNumber { get; init; }
    public string? NiNumber { get; init; }
    public string? NhsNumber { get; init; }

    public DateOnly? DateOfDeath { get; init; }
    public bool? IsDeceased { get; init; }

    public int? AddressId { get; init; }
    public int? PracticeId { get; init; }
}
