namespace OceanWebSystems.SampleData.Core.Models;

public sealed class Address
{
    public int Id { get; init; }

    public string? AddressLine1 { get; init; }
    public string? AddressLine2 { get; init; }
    public string? AddressLine3 { get; init; }
    public string? AddressLine4 { get; init; }
    public string? Postcode { get; init; }

    public int? CouncilAreaId { get; init; }
    public int? HscpId { get; init; }
    public int? HealthBoardId { get; init; }
}
