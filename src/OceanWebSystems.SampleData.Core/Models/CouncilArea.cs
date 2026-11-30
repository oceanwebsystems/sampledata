namespace OceanWebSystems.SampleData.Core.Models;

public sealed class CouncilArea
{
    public int Id { get; init; }
    public string? Code { get; init; }
    public string? Name { get; init; }
    public bool IsInactive { get; init; }
    public DateOnly? EffectiveDate { get; init; }
    public DateOnly? IneffectiveDate { get; init; }
}
