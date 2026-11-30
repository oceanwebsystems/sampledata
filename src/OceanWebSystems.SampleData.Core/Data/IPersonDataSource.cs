using OceanWebSystems.SampleData.Core.Models;

namespace OceanWebSystems.SampleData.Core.Data;

public interface IPersonDataSource
{
    Task<Person?> GetPersonAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Person?> GetRandomPersonAsync(
        int seed,
        bool includeDeceased = false,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Person>> GetRandomPeopleAsync(
        int count,
        int seed,
        bool includeDeceased = false,
        CancellationToken cancellationToken = default);
}
