namespace ERS.DTOs;

/// <summary>Filter for the doctor, nurse and helper lists.</summary>
public sealed record StaffQuery(int? DepartmentId = null, string? Search = null);
