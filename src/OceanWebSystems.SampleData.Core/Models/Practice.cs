namespace OceanWebSystems.SampleData.Core.Models;

public sealed class Practice
{
    public int Id { get; init; }

    public required string Code { get; init; }
    public string? Name { get; init; }

    public string? AddressLine1 { get; init; }
    public string? AddressLine2 { get; init; }
    public string? AddressLine3 { get; init; }
    public string? Postcode { get; init; }
    public string? TelephoneNumber { get; init; }

    public string? GmsPmsIndicator { get; init; }
    public string? ChpCode { get; init; }

    public DateOnly? EffectiveDate { get; init; }
    public DateOnly? IneffectiveDate { get; init; }
    public DateOnly? AttainedCurrentChpStatusDate { get; init; }

    public bool IsHealthCentre { get; init; }
    public bool IsInactive { get; init; }

    public int? HealthBoardId { get; init; }
}
