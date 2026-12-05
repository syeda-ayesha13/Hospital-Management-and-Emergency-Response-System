using ERS.Data;
using ERS.Services;
using Microsoft.Extensions.Configuration;

namespace ERS.Tests.CoreIdentity;

/// <summary>Runs only when HMERS_TEST_CONNECTION points at a THROW-AWAY copy of HMERS (never the real one).</summary>
public sealed class DatabaseFactAttribute : FactAttribute
{
    public const string EnvironmentVariable = "HMERS_TEST_CONNECTION";

    public DatabaseFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(EnvironmentVariable)))
        {
            Skip = $"Set {EnvironmentVariable} to a test copy of HMERS to run database tests.";
        }
    }
}

public sealed class FakeCurrentUser : ICurrentUser
{
    public FakeCurrentUser(string? role = null, int? doctorId = null, int? nurseId = null)
    {
        Role = role;
        DoctorId = doctorId;
        NurseId = nurseId;
    }

    public bool IsAuthenticated => Role is not null;
    public int? UserId => Role is null ? null : 1;
    public string? Role { get; }
    public int? DoctorId { get; }
    public int? NurseId { get; }
}

/// <summary>A clock fixed at a given local time.</summary>
public sealed class FixedClock : TimeProvider
{
    private readonly DateTimeOffset _now;
    public FixedClock(DateTime local) => _now = new DateTimeOffset(local, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => _now;
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}

public static class TestDatabase
{
    public static IDbConnectionFactory Factory()
    {
        var cs = Environment.GetEnvironmentVariable(DatabaseFactAttribute.EnvironmentVariable)!;
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:HMERS"] = cs })
            .Build();
        return new SqlConnectionFactory(config);
    }
}
