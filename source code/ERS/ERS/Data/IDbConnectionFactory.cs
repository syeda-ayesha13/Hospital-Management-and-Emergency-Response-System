using System.Data.Common;

namespace ERS.Data;

/// <summary>
/// The only way services get a database connection (plain ADO.NET, no ORM).
/// Registered as a singleton; the connection string comes from configuration
/// (<c>ConnectionStrings:HMERS</c>), never from code.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Returns a NEW, already-open connection to the HMERS database.
    /// The caller owns it and must dispose it: <c>await using var conn = await factory.OpenConnectionAsync(ct);</c>
    /// </summary>
    Task<DbConnection> OpenConnectionAsync(CancellationToken ct = default);
}
