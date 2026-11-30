using System.Globalization;
using Microsoft.Data.Sqlite;
using OceanWebSystems.SampleData.Core.Data;
using OceanWebSystems.SampleData.Core.Models;

namespace OceanWebSystems.SampleData.Sqlite;

public sealed class SqliteSampleDataProvider : ISampleDataProvider
{
    private readonly string _connectionString;

    public SqliteSampleDataProvider(string databasePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(databasePath);

        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = Path.GetFullPath(databasePath),
            Mode = SqliteOpenMode.ReadOnly
        };

        _connectionString = builder.ToString();
    }

    // People

    public async Task<Person?> GetPersonAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);

        await using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT Id, Title, GivenName, MiddleName, FamilyName,
                   DateOfBirth, Sex, ChiNumber, NiNumber, NhsNumber,
                   DateOfDeath, IsDeceased, AddressId, PracticeId
            FROM People
            WHERE Id = @Id
            """;

        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        return await reader.ReadAsync(cancellationToken)
            ? ReadPerson(reader)
            : null;
    }

    public async Task<Person?> GetRandomPersonAsync(
        int seed,
        bool includeDeceased = false,
        CancellationToken cancellationToken = default)
    {
        var people = await GetRandomPeopleAsync(
            1, seed, includeDeceased, cancellationToken);

        return people.FirstOrDefault();
    }

    public async Task<IReadOnlyList<Person>> GetRandomPeopleAsync(
        int count,
        int seed,
        bool includeDeceased = false,
        CancellationToken cancellationToken = default)
    {
        ValidateCount(count);

        if (count == 0)
            return Array.Empty<Person>();

        var sql = """
            SELECT Id, Title, GivenName, MiddleName, FamilyName,
                   DateOfBirth, Sex, ChiNumber, NiNumber, NhsNumber,
                   DateOfDeath, IsDeceased, AddressId, PracticeId
            FROM People
            """ +
            (includeDeceased ? "" : "\nWHERE COALESCE(IsDeceased, 0) = 0") +
            "\nORDER BY Id";

        return await SelectRandomAsync(
            sql, count, seed, ReadPerson, cancellationToken);
    }

    // Addresses

    public async Task<Address?> GetAddressAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);

        await using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT Id, AddressLine1, AddressLine2, AddressLine3,
                   AddressLine4, Postcode, CouncilAreaId, HscpId,
                   HealthBoardId
            FROM Addresses
            WHERE Id = @Id
            """;

        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        return await reader.ReadAsync(cancellationToken)
            ? ReadAddress(reader)
            : null;
    }

    public async Task<Address?> GetRandomAddressAsync(
        int seed,
        CancellationToken cancellationToken = default)
    {
        var addresses = await GetRandomAddressesAsync(
            1, seed, cancellationToken);

        return addresses.FirstOrDefault();
    }

    public async Task<IReadOnlyList<Address>> GetRandomAddressesAsync(
        int count,
        int seed,
        CancellationToken cancellationToken = default)
    {
        ValidateCount(count);

        if (count == 0)
            return Array.Empty<Address>();

        const string sql = """
            SELECT Id, AddressLine1, AddressLine2, AddressLine3,
                   AddressLine4, Postcode, CouncilAreaId, HscpId,
                   HealthBoardId
            FROM Addresses
            ORDER BY Id
            """;

        return await SelectRandomAsync(
            sql, count, seed, ReadAddress, cancellationToken);
    }

    // Practices

    public async Task<Practice?> GetPracticeAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);

        await using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT Id, Code, Name, AddressLine1, AddressLine2,
                   AddressLine3, Postcode, TelephoneNumber,
                   GmsPmsIndicator, ChpCode, EffectiveDate,
                   IneffectiveDate, AttainedCurrentChpStatusDate,
                   IsHealthCentre, IsInactive, HealthBoardId
            FROM Practices
            WHERE Id = @Id
            """;

        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        return await reader.ReadAsync(cancellationToken)
            ? ReadPractice(reader)
            : null;
    }

    public async Task<IReadOnlyList<Practice>> GetPracticesAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Code, Name, AddressLine1, AddressLine2,
                   AddressLine3, Postcode, TelephoneNumber,
                   GmsPmsIndicator, ChpCode, EffectiveDate,
                   IneffectiveDate, AttainedCurrentChpStatusDate,
                   IsHealthCentre, IsInactive, HealthBoardId
            FROM Practices
            ORDER BY Id
            """;

        return await GetAllAsync(sql, ReadPractice, cancellationToken);
    }

    // Council areas

    public async Task<IReadOnlyList<CouncilArea>> GetCouncilAreasAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Code, Name, IsInactive, EffectiveDate, IneffectiveDate
            FROM CouncilAreas
            ORDER BY Id
            """;

        return await GetAllAsync(sql, ReadCouncilArea, cancellationToken);
    }

    // HSCPs

    public async Task<IReadOnlyList<Hscp>> GetHscpsAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Code, Name, IsInactive, EffectiveDate, IneffectiveDate
            FROM Hscps
            ORDER BY Id
            """;

        return await GetAllAsync(sql, ReadHscp, cancellationToken);
    }

    // Health boards

    public async Task<IReadOnlyList<HealthBoard>> GetHealthBoardsAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Name, ShortName, CypherCode, GssCode,
                   UnifiedCode, IsInactive, AddressLine1, AddressLine2,
                   AddressLine3, AddressLine4, AddressLine5, Postcode,
                   EffectiveDate, IneffectiveDate
            FROM HealthBoards
            ORDER BY Id
            """;

        return await GetAllAsync(sql, ReadHealthBoard, cancellationToken);
    }

    // Shared query methods

    private async Task<SqliteConnection> OpenConnectionAsync(
        CancellationToken cancellationToken)
    {
        var connection = new SqliteConnection(_connectionString);

        try
        {
            await connection.OpenAsync(cancellationToken);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    private async Task<IReadOnlyList<T>> SelectRandomAsync<T>(
        string sql,
        int count,
        int seed,
        Func<SqliteDataReader, T> map,
        CancellationToken cancellationToken)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var random = new SeededRandom(seed);
        var results = new List<T>(count);
        long rowsSeen = 0;

        while (await reader.ReadAsync(cancellationToken))
        {
            if (rowsSeen < count)
            {
                results.Add(map(reader));
            }
            else
            {
                var index = random.NextInt64(rowsSeen + 1);

                if (index < count)
                    results[(int)index] = map(reader);
            }

            rowsSeen++;
        }

        random.Shuffle(results);

        return results;
    }

    private async Task<IReadOnlyList<T>> GetAllAsync<T>(
        string sql,
        Func<SqliteDataReader, T> map,
        CancellationToken cancellationToken)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var results = new List<T>();

        while (await reader.ReadAsync(cancellationToken))
            results.Add(map(reader));

        return results;
    }

    private static void ValidateCount(int count)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(
                nameof(count), "Count cannot be negative.");
    }

    // Model mapping

    private static Person ReadPerson(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Title = GetString(reader, 1),
        GivenName = GetString(reader, 2),
        MiddleName = GetString(reader, 3),
        FamilyName = GetString(reader, 4),
        DateOfBirth = GetDateOnly(reader, 5),
        Sex = GetNullableInt(reader, 6),
        ChiNumber = GetString(reader, 7),
        NiNumber = GetString(reader, 8),
        NhsNumber = GetString(reader, 9),
        DateOfDeath = GetDateOnly(reader, 10),
        IsDeceased = GetNullableBool(reader, 11),
        AddressId = GetNullableInt(reader, 12),
        PracticeId = GetNullableInt(reader, 13)
    };

    private static Address ReadAddress(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        AddressLine1 = GetString(reader, 1),
        AddressLine2 = GetString(reader, 2),
        AddressLine3 = GetString(reader, 3),
        AddressLine4 = GetString(reader, 4),
        Postcode = GetString(reader, 5),
        CouncilAreaId = GetNullableInt(reader, 6),
        HscpId = GetNullableInt(reader, 7),
        HealthBoardId = GetNullableInt(reader, 8)
    };

    private static Practice ReadPractice(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Code = reader.GetString(1),
        Name = GetString(reader, 2),
        AddressLine1 = GetString(reader, 3),
        AddressLine2 = GetString(reader, 4),
        AddressLine3 = GetString(reader, 5),
        Postcode = GetString(reader, 6),
        TelephoneNumber = GetString(reader, 7),
        GmsPmsIndicator = GetString(reader, 8),
        ChpCode = GetString(reader, 9),
        EffectiveDate = GetDateOnly(reader, 10),
        IneffectiveDate = GetDateOnly(reader, 11),
        AttainedCurrentChpStatusDate = GetDateOnly(reader, 12),
        IsHealthCentre = reader.GetInt32(13) != 0,
        IsInactive = reader.GetInt32(14) != 0,
        HealthBoardId = GetNullableInt(reader, 15)
    };

    private static CouncilArea ReadCouncilArea(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Code = GetString(reader, 1),
        Name = GetString(reader, 2),
        IsInactive = reader.GetInt32(3) != 0,
        EffectiveDate = GetDateOnly(reader, 4),
        IneffectiveDate = GetDateOnly(reader, 5)
    };

    private static Hscp ReadHscp(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Code = GetString(reader, 1),
        Name = GetString(reader, 2),
        IsInactive = reader.GetInt32(3) != 0,
        EffectiveDate = GetDateOnly(reader, 4),
        IneffectiveDate = GetDateOnly(reader, 5)
    };

    private static HealthBoard ReadHealthBoard(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Name = GetString(reader, 1),
        ShortName = GetString(reader, 2),
        CypherCode = GetString(reader, 3),
        GssCode = GetString(reader, 4),
        UnifiedCode = GetString(reader, 5),
        IsInactive = reader.GetInt32(6) != 0,
        AddressLine1 = GetString(reader, 7),
        AddressLine2 = GetString(reader, 8),
        AddressLine3 = GetString(reader, 9),
        AddressLine4 = GetString(reader, 10),
        AddressLine5 = GetString(reader, 11),
        Postcode = GetString(reader, 12),
        EffectiveDate = GetDateOnly(reader, 13),
        IneffectiveDate = GetDateOnly(reader, 14)
    };

    // SQLite value helpers

    private static string? GetString(SqliteDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

    private static int? GetNullableInt(SqliteDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);

    private static bool? GetNullableBool(SqliteDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal) != 0;

    private static DateOnly? GetDateOnly(SqliteDataReader reader, int ordinal)
    {
        if (reader.IsDBNull(ordinal))
            return null;

        var value = reader.GetValue(ordinal);

        return value switch
        {
            DateTime dateTime => DateOnly.FromDateTime(dateTime),
            string text => DateOnly.Parse(
                text, CultureInfo.InvariantCulture),
            _ => throw new InvalidCastException(
                $"Cannot convert {value.GetType().Name} to DateOnly.")
        };
    }
}
