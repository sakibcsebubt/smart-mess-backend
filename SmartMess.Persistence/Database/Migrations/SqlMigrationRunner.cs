using System.Data.Common;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace SmartMess.Persistence.Database.Migrations;

/// <summary>Runs the SQL scripts of Changelog.yaml in order, each one once and in its own transaction.</summary>
public static class SqlMigrationRunner
{
    private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Database");

    /// <summary>Stops at the first problem and throws, so the API never runs on a half-updated database.</summary>
    public static async Task RunAsync(SmartMessDbContext db, ILogger logger)
    {
        var creator = db.GetService<IRelationalDatabaseCreator>();
        if (!await creator.ExistsAsync()) await creator.CreateAsync();

        var migrations = Load();
        var connection = db.Database.GetDbConnection();
        await db.Database.OpenConnectionAsync();
        try
        {
            await ExecuteAsync(connection, """
                DECLARE @result int;
                EXEC @result = sp_getapplock @Resource = 'smart-mess-migrations', @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = 60000;
                IF @result < 0 THROW 50000, 'Another instance is still running the migrations.', 1;
                """);
            await ExecuteAsync(connection, """
                IF OBJECT_ID(N'dbo.SchemaMigrations', N'U') IS NULL
                    CREATE TABLE [dbo].[SchemaMigrations] (
                        [Id] nvarchar(150) NOT NULL CONSTRAINT [PK_SchemaMigrations] PRIMARY KEY,
                        [FileName] nvarchar(255) NOT NULL CONSTRAINT [UQ_SchemaMigrations_FileName] UNIQUE,
                        [Checksum] char(64) NOT NULL,
                        [Author] nvarchar(100) NOT NULL,
                        [Description] nvarchar(500) NOT NULL,
                        [AppliedAt] datetimeoffset NOT NULL
                    );
                """);

            var applied = await ReadAppliedAsync(connection);
            var count = 0;
            foreach (var migration in migrations)
            {
                if (applied.TryGetValue(migration.Id, out var checksum))
                {
                    if (checksum != migration.Checksum)
                        throw new InvalidOperationException($"The migration '{migration.Id}' was changed after it had run. Undo the change and write a new migration.");
                    continue;
                }
                logger.LogInformation("Applying migration {Id}", migration.Id);
                await ApplyAsync(connection, migration);
                count++;
            }
            logger.LogInformation("Database is up to date: {New} migrations applied now, {Total} in total", count, migrations.Count);
        }
        finally
        {
            // Explicit, because the connection goes back to the pool and would keep the lock there.
            await ExecuteAsync(connection, "IF APPLOCK_MODE('public', 'smart-mess-migrations', 'Session') <> 'NoLock' EXEC sp_releaseapplock @Resource = 'smart-mess-migrations', @LockOwner = 'Session';");
            await db.Database.CloseConnectionAsync();
        }
    }

    public static IReadOnlyList<SqlMigration> Load()
    {
        var changelog = new DeserializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).Build()
            .Deserialize<Changelog>(File.ReadAllText(Path.Combine(Folder, "Changelog.yaml")));
        if (changelog.Migrations.DistinctBy(m => m.Id).Count() != changelog.Migrations.Count)
            throw new InvalidOperationException("Changelog.yaml contains the same id twice.");

        return changelog.Migrations.Select(entry =>
        {
            var content = File.ReadAllText(Path.Combine(Folder, "Db", entry.Filename)).Replace("\r\n", "\n");
            return new SqlMigration(entry.Id, entry.Filename, entry.Description, entry.Author, content,
                Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content))));
        }).ToList();
    }

    private static async Task ApplyAsync(DbConnection connection, SqlMigration migration)
    {
        await using var transaction = await connection.BeginTransactionAsync();
        try
        {
            await ExecuteAsync(connection, migration.Content, transaction);
            await ExecuteAsync(connection,
                "INSERT INTO [dbo].[SchemaMigrations] VALUES (@id, @file, @checksum, @author, @description, SYSDATETIMEOFFSET());", transaction,
                ("@id", migration.Id), ("@file", migration.FileName), ("@checksum", migration.Checksum), ("@author", migration.Author), ("@description", migration.Description));
            await transaction.CommitAsync();
        }
        catch (DbException e)
        {
            throw new InvalidOperationException($"The migration '{migration.Id}' failed: {e.Message}", e);
        }
    }

    private static async Task<Dictionary<string, string>> ReadAppliedAsync(DbConnection connection)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT [Id], [Checksum] FROM [dbo].[SchemaMigrations];";
        await using var reader = await command.ExecuteReaderAsync();
        var applied = new Dictionary<string, string>();
        while (await reader.ReadAsync()) applied[reader.GetString(0)] = reader.GetString(1);
        return applied;
    }

    private static async Task ExecuteAsync(DbConnection connection, string sql, DbTransaction? transaction = null, params (string Name, string Value)[] parameters)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Transaction = transaction;
        command.CommandTimeout = 120;
        foreach (var (name, value) in parameters)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value;
            command.Parameters.Add(parameter);
        }
        await command.ExecuteNonQueryAsync();
    }

    private sealed class Changelog
    {
        public List<Entry> Migrations { get; set; } = [];
    }

    private sealed class Entry
    {
        public string Id { get; set; } = "";
        public string Filename { get; set; } = "";
        public string Description { get; set; } = "";
        public string Author { get; set; } = "";
    }
}

public record SqlMigration(string Id, string FileName, string Description, string Author, string Content, string Checksum);
