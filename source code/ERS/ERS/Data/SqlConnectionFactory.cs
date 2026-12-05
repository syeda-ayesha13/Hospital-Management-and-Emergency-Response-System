
using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace ERS.Data;

public sealed class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("HMERS");

        if (string.IsNullOrWhiteSpace(cs) ||
            cs.Contains("YOUR_SERVER", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:HMERS is not configured.");
        }

        _connectionString = cs;
    }

    public async Task<DbConnection> OpenConnectionAsync(
        CancellationToken ct = default)
    {
        var connection = new SqlConnection(_connectionString);

        try
        {
            await connection.OpenAsync(ct);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
