using System.Text.Json.Serialization;

namespace ERS.Core.Models;

/// <summary>Kind of hospital staff member. Used by on-duty lookups and shifts.
/// Written to JSON as text ("Doctor", "Nurse", "Helper").</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StaffType
{
    Doctor,
    Nurse,
    Helper
}
