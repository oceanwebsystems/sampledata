using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;

namespace OceanWebSystems.SampleData.Builder;

public sealed class DatabaseBuilder
{
    private const int SampleSize = 1_000_000;

    private const int BatchSize = 50_000;

    private readonly string _sqlConnectionString;
    private readonly string _outputPath;

    public DatabaseBuilder(string sqlConnectionString, string outputPath)
    {
        _sqlConnectionString = sqlConnectionString;
        _outputPath = outputPath;
    }

    public async Task BuildAsync()
    {
        Console.WriteLine("Starting demographics database export.");
        Console.WriteLine($"Output: {_outputPath}");

        Directory.CreateDirectory(
            Path.GetDirectoryName(_outputPath)!);

        if (File.Exists(_outputPath))
            File.Delete(_outputPath);

        var sqliteConnectionString = new SqliteConnectionStringBuilder
        {
            DataSource = _outputPath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Pooling = false
        }.ToString();

        await using var sqlConnection =
            new SqlConnection(_sqlConnectionString);

        await sqlConnection.OpenAsync();

        await CreatePeopleSampleAsync(sqlConnection);

        await using var sqliteConnection =
            new SqliteConnection(sqliteConnectionString);

        await sqliteConnection.OpenAsync();

        await ExecuteSqliteAsync(sqliteConnection, """
            PRAGMA foreign_keys = ON;
            PRAGMA journal_mode = WAL;
            PRAGMA synchronous = NORMAL;
            PRAGMA cache_size = -64000;
            PRAGMA temp_store = MEMORY;
            """);

        await CreateSchemaAsync(sqliteConnection);

        // Reference tables first, followed by dependent tables.
        await ExportTableAsync(sqlConnection, sqliteConnection,
            "CouncilAreas",
            """
            SELECT Id, Code, Name, IsInactive, EffectiveDate,
                   IneffectiveDate
            FROM dbo.CouncilAreas
            ORDER BY Id
            """,
            """
            INSERT INTO CouncilAreas
            (Id, Code, Name, IsInactive, EffectiveDate, IneffectiveDate)
            VALUES
            (@p0, @p1, @p2, @p3, @p4, @p5)
            """,
            6);

        await ExportTableAsync(sqlConnection, sqliteConnection,
            "Hscps",
            """
            SELECT Id, Code, Name, IsInactive, EffectiveDate,
                   IneffectiveDate
            FROM dbo.Hscps
            ORDER BY Id
            """,
            """
            INSERT INTO Hscps
            (Id, Code, Name, IsInactive, EffectiveDate, IneffectiveDate)
            VALUES
            (@p0, @p1, @p2, @p3, @p4, @p5)
            """,
            6);

        await ExportTableAsync(sqlConnection, sqliteConnection,
            "HealthBoards",
            """
            SELECT Id, Name, ShortName, CypherCode, GssCode,
                   UnifiedCode, IsInactive, AddressLine1, AddressLine2,
                   AddressLine3, AddressLine4, AddressLine5, Postcode,
                   EffectiveDate, IneffectiveDate
            FROM dbo.HealthBoards
            ORDER BY Id
            """,
            """
            INSERT INTO HealthBoards
            (Id, Name, ShortName, CypherCode, GssCode, UnifiedCode,
             IsInactive, AddressLine1, AddressLine2, AddressLine3,
             AddressLine4, AddressLine5, Postcode, EffectiveDate,
             IneffectiveDate)
            VALUES
            (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9,
             @p10, @p11, @p12, @p13, @p14)
            """,
            15);

        await ExportTableAsync(sqlConnection, sqliteConnection,
            "Practices",
            """
            SELECT Id, Code, Name, AddressLine1, AddressLine2,
                   AddressLine3, Postcode, TelephoneNumber,
                   GmsPmsIndicator, ChpCode, EffectiveDate,
                   IneffectiveDate, AttainedCurrentChpStatusDate,
                   IsHealthCentre, IsInactive, HealthBoardId
            FROM dbo.Practices
            ORDER BY Id
            """,
            """
            INSERT INTO Practices
            (Id, Code, Name, AddressLine1, AddressLine2, AddressLine3,
             Postcode, TelephoneNumber, GmsPmsIndicator, ChpCode,
             EffectiveDate, IneffectiveDate, AttainedCurrentChpStatusDate,
             IsHealthCentre, IsInactive, HealthBoardId)
            VALUES
            (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7,
             @p8, @p9, @p10, @p11, @p12, @p13, @p14, @p15)
            """,
            16);

        await ExportTableAsync(sqlConnection, sqliteConnection,
            "Addresses",
            """
            SELECT a.Id, a.AddressLine1, a.AddressLine2, a.AddressLine3,
                   a.AddressLine4, a.Postcode, a.CouncilAreaId, a.HscpId,
                   a.HealthBoardId
            FROM dbo.Addresses a
            INNER JOIN #SelectedAddressIds selected
                ON selected.Id = a.Id
            ORDER BY a.Id
            """,
            """
            INSERT INTO Addresses
            (Id, AddressLine1, AddressLine2, AddressLine3, AddressLine4,
             Postcode, CouncilAreaId, HscpId, HealthBoardId)
            VALUES
            (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8)
            """,
            9);

        await ExportTableAsync(sqlConnection, sqliteConnection,
            "People",
            """
            SELECT p.Id, p.Title, p.GivenName, p.MiddleName, p.FamilyName,
                   p.DateOfBirth, p.Sex, p.ChiNumber, p.NiNumber, p.NhsNumber,
                   p.DateOfDeath, p.IsDeceased, p.AddressId, p.PracticeId
            FROM dbo.People p
            INNER JOIN #SelectedPeopleIds selected
                ON selected.Id = p.Id
            ORDER BY p.Id
            """,
            """
            INSERT INTO People
            (Id, Title, GivenName, MiddleName, FamilyName, DateOfBirth,
             Sex, ChiNumber, NiNumber, NhsNumber, DateOfDeath,
             IsDeceased, AddressId, PracticeId)
            VALUES
            (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7,
             @p8, @p9, @p10, @p11, @p12, @p13)
            """,
            14);

        Console.WriteLine("Creating indexes...");
        await CreateIndexesAsync(sqliteConnection);

        Console.WriteLine("Checking foreign key integrity...");
        await CheckForeignKeysAsync(sqliteConnection);

        await ExecuteSqliteAsync(sqliteConnection, "PRAGMA journal_mode = DELETE;");

        var file = new FileInfo(_outputPath);

        Console.WriteLine();
        Console.WriteLine("Export complete.");
        Console.WriteLine($"Database: {file.FullName}");
        Console.WriteLine($"Size: {file.Length / 1024d / 1024d:N1} MB");
    }


    private static async Task CreatePeopleSampleAsync(
        SqlConnection connection)
    {
        Console.WriteLine($"Selecting {SampleSize:N0} random people...");

        await using var command = connection.CreateCommand();

        command.CommandTimeout = 0;
        command.CommandText = $"""
        SELECT TOP ({SampleSize}) Id
        INTO #SelectedPeopleIds
        FROM dbo.People
        ORDER BY NEWID();

        CREATE UNIQUE CLUSTERED INDEX IX_SelectedPeopleIds
            ON #SelectedPeopleIds(Id);

        SELECT DISTINCT p.AddressId AS Id
        INTO #SelectedAddressIds
        FROM dbo.People p
        INNER JOIN #SelectedPeopleIds selected
            ON selected.Id = p.Id
        WHERE p.AddressId IS NOT NULL;

        CREATE UNIQUE CLUSTERED INDEX IX_SelectedAddressIds
            ON #SelectedAddressIds(Id);
        """;

        await command.ExecuteNonQueryAsync();

        Console.WriteLine("  Sample selected.");
    }


    private static async Task CreateSchemaAsync(SqliteConnection connection)
    {
        Console.WriteLine("Creating SQLite schema...");

        await ExecuteSqliteAsync(connection, """
            CREATE TABLE CouncilAreas
            (
                Id INTEGER PRIMARY KEY,
                Code TEXT,
                Name TEXT,
                IsInactive INTEGER NOT NULL,
                EffectiveDate TEXT NOT NULL,
                IneffectiveDate TEXT
            );

            CREATE TABLE Hscps
            (
                Id INTEGER PRIMARY KEY,
                Code TEXT,
                Name TEXT,
                IsInactive INTEGER NOT NULL,
                EffectiveDate TEXT NOT NULL,
                IneffectiveDate TEXT
            );

            CREATE TABLE HealthBoards
            (
                Id INTEGER PRIMARY KEY,
                Name TEXT,
                ShortName TEXT,
                CypherCode TEXT,
                GssCode TEXT,
                UnifiedCode TEXT,
                IsInactive INTEGER NOT NULL,
                AddressLine1 TEXT,
                AddressLine2 TEXT,
                AddressLine3 TEXT,
                AddressLine4 TEXT,
                AddressLine5 TEXT,
                Postcode TEXT,
                EffectiveDate TEXT NOT NULL,
                IneffectiveDate TEXT
            );

            CREATE TABLE Practices
            (
                Id INTEGER PRIMARY KEY,
                Code TEXT NOT NULL,
                Name TEXT,
                AddressLine1 TEXT,
                AddressLine2 TEXT,
                AddressLine3 TEXT,
                Postcode TEXT,
                TelephoneNumber TEXT,
                GmsPmsIndicator TEXT,
                ChpCode TEXT,
                EffectiveDate TEXT,
                IneffectiveDate TEXT,
                AttainedCurrentChpStatusDate TEXT,
                IsHealthCentre INTEGER NOT NULL,
                IsInactive INTEGER NOT NULL,
                HealthBoardId INTEGER,
                FOREIGN KEY (HealthBoardId) REFERENCES HealthBoards(Id)
            );

            CREATE TABLE Addresses
            (
                Id INTEGER PRIMARY KEY,
                AddressLine1 TEXT,
                AddressLine2 TEXT,
                AddressLine3 TEXT,
                AddressLine4 TEXT,
                Postcode TEXT,
                CouncilAreaId INTEGER,
                HscpId INTEGER,
                HealthBoardId INTEGER,
                FOREIGN KEY (CouncilAreaId) REFERENCES CouncilAreas(Id),
                FOREIGN KEY (HscpId) REFERENCES Hscps(Id),
                FOREIGN KEY (HealthBoardId) REFERENCES HealthBoards(Id)
            );

            CREATE TABLE People
            (
                Id INTEGER PRIMARY KEY,
                Title TEXT,
                GivenName TEXT,
                MiddleName TEXT,
                FamilyName TEXT,
                DateOfBirth TEXT,
                Sex INTEGER,
                ChiNumber TEXT,
                NiNumber TEXT,
                NhsNumber TEXT,
                DateOfDeath TEXT,
                IsDeceased INTEGER,
                AddressId INTEGER,
                PracticeId INTEGER,
                FOREIGN KEY (AddressId) REFERENCES Addresses(Id),
                FOREIGN KEY (PracticeId) REFERENCES Practices(Id)
            );
            """);
    }

    private static async Task ExportTableAsync(
        SqlConnection sqlConnection,
        SqliteConnection sqliteConnection,
        string tableName,
        string selectSql,
        string insertSql,
        int columnCount)
    {
        Console.WriteLine($"Exporting {tableName}...");

        await using var sqlCommand = new SqlCommand(selectSql, sqlConnection)
        {
            CommandTimeout = 0
        };

        await using var reader = await sqlCommand.ExecuteReaderAsync(
            CommandBehavior.SequentialAccess);

        long totalRows = 0;
        var finished = false;

        while (!finished)
        {
            await using var transaction =
                await sqliteConnection.BeginTransactionAsync();

            await using var insertCommand =
                sqliteConnection.CreateCommand();

            insertCommand.Transaction = (SqliteTransaction)transaction;
            insertCommand.CommandText = insertSql;

            for (var i = 0; i < columnCount; i++)
                insertCommand.Parameters.Add(
                    new SqliteParameter($"@p{i}", DBNull.Value));

            insertCommand.Prepare();

            var batchRows = 0;

            while (batchRows < BatchSize && await reader.ReadAsync())
            {
                for (var i = 0; i < columnCount; i++)
                {
                    var value = reader.GetValue(i);

                    insertCommand.Parameters[i].Value =
                        ConvertValue(value);
                }

                await insertCommand.ExecuteNonQueryAsync();

                batchRows++;
                totalRows++;
            }

            await transaction.CommitAsync();

            if (batchRows == 0)
                finished = true;

            if (totalRows > 0 && totalRows % 500_000 == 0)
                Console.WriteLine($"  {totalRows:N0} rows...");
        }

        Console.WriteLine($"  Completed: {totalRows:N0} rows.");
    }

    private static object ConvertValue(object value)
    {
        if (value == DBNull.Value)
            return DBNull.Value;

        return value switch
        {
            DateTime dateTime =>
                dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),

            bool boolean => boolean ? 1 : 0,

            _ => value
        };
    }

    private static async Task CreateIndexesAsync(SqliteConnection connection)
    {
        await ExecuteSqliteAsync(connection, """
            CREATE INDEX IX_People_DateOfBirth ON People(DateOfBirth);
            CREATE INDEX IX_People_Sex ON People(Sex);
            CREATE INDEX IX_People_PracticeId ON People(PracticeId);
            CREATE INDEX IX_People_AddressId ON People(AddressId);

            CREATE INDEX IX_Addresses_Postcode ON Addresses(Postcode);
            CREATE INDEX IX_Addresses_CouncilAreaId ON Addresses(CouncilAreaId);
            CREATE INDEX IX_Addresses_HscpId ON Addresses(HscpId);
            CREATE INDEX IX_Addresses_HealthBoardId ON Addresses(HealthBoardId);

            CREATE INDEX IX_Practices_HealthBoardId ON Practices(HealthBoardId);
            """);
    }

    private static async Task CheckForeignKeysAsync(SqliteConnection connection)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_key_check;";

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            throw new InvalidOperationException(
                $"Foreign key violation in table {reader.GetString(0)}, " +
                $"row {reader.GetValue(1)}.");
        }

        Console.WriteLine("  Foreign key check passed.");
    }

    private static async Task ExecuteSqliteAsync(
        SqliteConnection connection,
        string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }
}
