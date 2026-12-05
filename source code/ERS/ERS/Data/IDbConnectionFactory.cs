
using System.Data.Common;

namespace ERS.Data;

/// <summary>
/// Provides database connections to the HMERS database.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Returns a new, already-open database connection.
    /// </summary>
    Task<DbConnection> OpenConnectionAsync(CancellationToken ct = default);
}
