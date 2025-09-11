using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MathQuest.Infrastructure.Persistence;

namespace MathQuest.Tests.TestSupport;

public sealed class SqlServerTestDatabase : IAsyncDisposable
{
    public string DatabaseName { get; }
    public string ConnectionString { get; }

    private readonly string _masterConnection;

    // Windows(LocalDB) 예: (localdb)\MSSQLLocalDB
    // Docker/원격: "Server=localhost,11433;User Id=sa;Password=YourStrong!Pass;TrustServerCertificate=True"
    public SqlServerTestDatabase(string server = @"(localdb)\MSSQLLocalDB", string? userConn = null)
    {
        DatabaseName = $"MathQuest_Test_{Guid.NewGuid():N}";
        ConnectionString = $"Server={server};Initial Catalog={DatabaseName};Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=true";
        _masterConnection = $"Server={server};Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True";
        if (!string.IsNullOrWhiteSpace(userConn))
        {
            // 사용자가 sa 계정 문자열을 직접 주는 경우 그대로 사용 (DB명만 치환)
            var csb = new SqlConnectionStringBuilder(userConn) { InitialCatalog = DatabaseName };
            ConnectionString = csb.ToString();
            var masterCsb = new SqlConnectionStringBuilder(userConn) { InitialCatalog = "master" };
            _masterConnection = masterCsb.ToString();
        }
    }

    public async Task CreateAsync()
    {
        await using var conn = new SqlConnection(_masterConnection);
        await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $"IF DB_ID('{DatabaseName}') IS NULL CREATE DATABASE [{DatabaseName}];";
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task ApplyMigrationsAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;
        await using var db = new ApplicationDbContext(options);
        await db.Database.MigrateAsync(); // 마이그레이션이 없다면 EnsureCreatedAsync()로 대체
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            await using var conn = new SqlConnection(_masterConnection);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = $@"
IF DB_ID('{DatabaseName}') IS NOT NULL
BEGIN
  ALTER DATABASE [{DatabaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
  DROP DATABASE [{DatabaseName}];
END";
            await cmd.ExecuteNonQueryAsync();
        }
        catch
        {
            // 테스트 종료 시점 예외는 무시
        }
    }
}