namespace OceanWebSystems.SampleData.Core.Models;

public sealed class HealthBoard
{
    public int Id { get; init; }

    public string? Name { get; init; }
    public string? ShortName { get; init; }
    public string? CypherCode { get; init; }
    public string? GssCode { get; init; }
    public string? UnifiedCode { get; init; }

    public bool IsInactive { get; init; }

    public string? AddressLine1 { get; init; }
    public string? AddressLine2 { get; init; }
    public string? AddressLine3 { get; init; }
    public string? AddressLine4 { get; init; }
    public string? AddressLine5 { get; init; }
    public string? Postcode { get; init; }

    public DateOnly? EffectiveDate { get; init; }
    public DateOnly? IneffectiveDate { get; init; }
}
