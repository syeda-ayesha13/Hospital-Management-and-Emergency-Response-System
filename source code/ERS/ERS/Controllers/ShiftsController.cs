using ERS.Core.Models;
using ERS.DTOs;
using ERS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers;

/// <summary>Staff shifts. Read: Admin, Doctor, Nurse. Create: Admin.</summary>
[ApiController]
[Route("api/staff/shifts")]
public sealed class ShiftsController : ControllerBase
{
    private readonly IShiftService _shifts;

    public ShiftsController(IShiftService shifts) => _shifts = shifts;

    /// <summary>Shifts filtered by start date, staff type and staff ID (staffType: Doctor, Nurse or Helper).</summary>
    [HttpGet]
    [Authorize(Roles = Roles.ShiftReaderRoles)]
    [ProducesResponseType(typeof(IReadOnlyList<ShiftResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<ShiftResponseDto>>> Search([FromQuery] ShiftQuery query, CancellationToken ct)
        => Ok(await _shifts.SearchAsync(query, ct));

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(ShiftResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ShiftResponseDto>> Create([FromBody] CreateShiftDto dto, CancellationToken ct)
    {
        var created = await _shifts.CreateAsync(dto, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }
}
