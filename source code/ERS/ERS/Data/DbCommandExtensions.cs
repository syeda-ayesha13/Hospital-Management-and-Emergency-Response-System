
using System.Data;
using System.Data.Common;
using System.Text.Json;

namespace ERS.Data;

/// <summary>
/// Shared ADO.NET parameter and data-reader helpers.
/// </summary>
public static class DbCommandExtensions
{
    public static void AddParameter(
        this DbCommand cmd, string name, DbType type, object? value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.DbType = type;
        p.Value = value ?? DBNull.Value;
        cmd.Parameters.Add(p);
    }

    public static void AddInt(this DbCommand cmd, string name, int? value) =>
        cmd.AddParameter(name, DbType.Int32, value);

    /// <summary>Uses VARCHAR-compatible parameters for HMERS text columns.</summary>
    public static void AddText(this DbCommand cmd, string name, string? value) =>
        cmd.AddParameter(name, DbType.AnsiString, value);

    public static void AddDate(this DbCommand cmd, string name, DateOnly? value) =>
        cmd.AddParameter(name, DbType.Date, value?.ToDateTime(TimeOnly.MinValue));

    public static void AddTime(this DbCommand cmd, string name, TimeOnly? value) =>
        cmd.AddParameter(name, DbType.Time, value?.ToTimeSpan());

    /// <summary>Serializes IDs for SQL OPENJSON.</summary>
    public static void AddIdList(this DbCommand cmd, string name, IEnumerable<int> ids) =>
        cmd.AddParameter(name, DbType.String, JsonSerializer.Serialize(ids));

    /// <summary>Escapes LIKE wildcards for literal matching.</summary>
    public static string LikeContains(string text) =>
        "%" + text.Replace(@"\", @"\\")
                  .Replace("%", @"\%")
                  .Replace("_", @"\_")
                  .Replace("[", @"\[") + "%";

    public static string? GetStringOrNull(this DbDataReader r, int i) =>
        r.IsDBNull(i) ? null : r.GetString(i);

    public static int? GetIntOrNull(this DbDataReader r, int i) =>
        r.IsDBNull(i) ? null : r.GetInt32(i);

    public static DateOnly? GetDateOrNull(this DbDataReader r, int i) =>
        r.IsDBNull(i) ? null : DateOnly.FromDateTime(r.GetDateTime(i));

    public static DateOnly GetDate(this DbDataReader r, int i) =>
        DateOnly.FromDateTime(r.GetDateTime(i));

    public static TimeOnly GetTime(this DbDataReader r, int i) =>
        TimeOnly.FromTimeSpan(r.GetFieldValue<TimeSpan>(i));
}
