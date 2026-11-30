using OceanWebSystems.SampleData.Core.Models;

namespace OceanWebSystems.SampleData.Core.Data;

public interface IAddressDataSource
{
    Task<Address?> GetAddressAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Address?> GetRandomAddressAsync(
        int seed,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Address>> GetRandomAddressesAsync(
        int count,
        int seed,
        CancellationToken cancellationToken = default);
}