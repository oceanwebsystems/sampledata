using OceanWebSystems.SampleData.Core.Models;

namespace OceanWebSystems.SampleData.Core.Data;

public interface IReferenceDataSource
{
    Task<Practice?> GetPracticeAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Practice>> GetPracticesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CouncilArea>> GetCouncilAreasAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Hscp>> GetHscpsAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HealthBoard>> GetHealthBoardsAsync(
        CancellationToken cancellationToken = default);
}
