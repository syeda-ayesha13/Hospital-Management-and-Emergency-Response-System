using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

/// <summary>Search and paging for the patient list. Search matches names; it matches the
/// contact number only for roles that are allowed to see contact numbers.</summary>
public sealed record PatientQuery(
    string? Search = null,
    [Range(1, int.MaxValue)] int Page = 1,
    [Range(1, 100)] int PageSize = 20);
