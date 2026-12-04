using ERS.Core.Models;

namespace ERS.DTOs;

/// <summary>Filter for GET /api/staff/shifts. Date matches the day the shift starts.
/// StaffId needs StaffType (IDs are only unique within one staff type).</summary>
public sealed record ShiftQuery(DateOnly? Date = null, StaffType? StaffType = null, int? StaffId = null);
