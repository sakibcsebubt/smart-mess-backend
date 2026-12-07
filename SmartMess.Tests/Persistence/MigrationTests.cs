using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace SmartMess.Tests.Persistence;

public class MigrationTests
{
    private const string Columns = """
        SELECT CONCAT(TABLE_NAME, '.', COLUMN_NAME, ' ', DATA_TYPE, '(', CHARACTER_MAXIMUM_LENGTH, ',', NUMERIC_PRECISION, ',', NUMERIC_SCALE, ') ', IS_NULLABLE) AS Value
        FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME <> 'SchemaMigrations'
        """;

    private const string Indexes = """
        SELECT CONCAT(OBJECT_NAME(i.object_id), '.', i.name, ' unique=', i.is_unique, ' filter=', i.filter_definition, ' columns=',
            (SELECT STRING_AGG(c.name, ',') WITHIN GROUP (ORDER BY ic.key_ordinal) FROM sys.index_columns ic JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
             WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id)) AS Value
        FROM sys.indexes i JOIN sys.tables t ON t.object_id = i.object_id WHERE i.name IS NOT NULL AND t.name <> 'SchemaMigrations'
        """;

    private const string Keys = "SELECT CONCAT(name, ' ', OBJECT_NAME(referenced_object_id), ' ', delete_referential_action_desc COLLATE DATABASE_DEFAULT) AS Value FROM sys.foreign_keys";

    private static SmartMessDbContext Open()
    {
        var server = Environment.GetEnvironmentVariable("TEST_SQL") ?? "Server=localhost\\SQLEXPRESS;Trusted_Connection=True;TrustServerCertificate=True";
        return new SmartMessDbContext(new DbContextOptionsBuilder<SmartMessDbContext>().UseSqlServer($"{server};Database=smart_mess_test_{Guid.NewGuid():N}").Options);
    }

    private static async Task<List<string>> Read(SmartMessDbContext db, string sql) => (await db.Database.SqlQueryRaw<string>(sql).ToListAsync()).Order().ToList();

    [Fact]
    public async Task Scripts_create_exactly_the_tables_the_code_expects()
    {
        await using var scripts = Open();
        await using var model = Open();
        try
        {
            await SqlMigrationRunner.RunAsync(scripts, NullLogger.Instance);
            await model.Database.EnsureCreatedAsync();
            foreach (var sql in new[] { Columns, Indexes, Keys }) Assert.Equal(await Read(model, sql), await Read(scripts, sql));

            Assert.Equal((1, 3, 17), (await scripts.SystemSettings.CountAsync(), await scripts.MealTypes.CountAsync(), await scripts.ExpenseCategories.CountAsync()));
        }
        finally
        {
            await scripts.Database.EnsureDeletedAsync();
            await model.Database.EnsureDeletedAsync();
        }
    }

    [Fact]
    public async Task Scripts_run_once_and_leave_an_existing_database_as_it_is()
    {
        await using var db = Open();
        try
        {
            // A database from before the changelog: all tables and one changed setting, but no migration history.
            await db.Database.EnsureCreatedAsync();
            db.SystemSettings.Add(new SystemSettings { MessName = "Already in use" });
            await db.SaveChangesAsync();

            await SqlMigrationRunner.RunAsync(db, NullLogger.Instance);
            await SqlMigrationRunner.RunAsync(db, NullLogger.Instance);
            Assert.Equal("Already in use", (await db.SystemSettings.AsNoTracking().SingleAsync()).MessName);
            Assert.Equal(SqlMigrationRunner.Load().Count, (await Read(db, "SELECT Id AS Value FROM SchemaMigrations")).Count);

            // A script that was changed after it ran must stop the start.
            await db.Database.ExecuteSqlRawAsync("UPDATE SchemaMigrations SET Checksum = REPLICATE('0', 64) WHERE Id = 'create_table_master'");
            await Assert.ThrowsAsync<InvalidOperationException>(() => SqlMigrationRunner.RunAsync(db, NullLogger.Instance));
        }
        finally
        {
            await db.Database.EnsureDeletedAsync();
        }
    }
}
