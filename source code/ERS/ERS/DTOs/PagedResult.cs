namespace ERS.DTOs;

/// <summary>One page of results. The total is always called <c>TotalCount</c>.</summary>
/// <param name="Items">Items on this page.</param>
/// <param name="TotalCount">Number of items across all pages.</param>
/// <param name="Page">1-based page number.</param>
/// <param name="PageSize">Requested page size.</param>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize);
