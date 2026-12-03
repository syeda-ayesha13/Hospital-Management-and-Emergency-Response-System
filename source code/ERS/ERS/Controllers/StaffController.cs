using ERS.Core.Models;
using ERS.DTOs;
using ERS.Middleware;
using ERS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers;

/// <summary>Doctors, nurses and helpers (read-only). Contact numbers only for Admin and EmergencyCoordinator.</summary>
[ApiController]
[Route("api/staff")]
[Authorize(Roles = Roles.AllStaffRoles)]
public sealed class StaffController : ControllerBase
{
    private readonly IStaffService _staff;

    public StaffController(IStaffService staff) => _staff = staff;

    [HttpGet("doctors")]
    [ProducesResponseType(typeof(IReadOnlyList<DoctorResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<DoctorResponseDto>>> Doctors([FromQuery] StaffQuery query, CancellationToken ct)
        => Ok(await _staff.GetDoctorsAsync(query, ct));

    [HttpGet("doctors/{id:int}")]
    [ProducesResponseType(typeof(DoctorResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DoctorResponseDto>> Doctor(int id, CancellationToken ct)
        => Ok(await _staff.GetDoctorByIdAsync(id, ct) ?? throw new NotFoundException($"Doctor {id} was not found."));

    [HttpGet("nurses")]
    [ProducesResponseType(typeof(IReadOnlyList<NurseResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<NurseResponseDto>>> Nurses([FromQuery] StaffQuery query, CancellationToken ct)
        => Ok(await _staff.GetNursesAsync(query, ct));

    [HttpGet("nurses/{id:int}")]
    [ProducesResponseType(typeof(NurseResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NurseResponseDto>> Nurse(int id, CancellationToken ct)
        => Ok(await _staff.GetNurseByIdAsync(id, ct) ?? throw new NotFoundException($"Nurse {id} was not found."));

    [HttpGet("helpers")]
    [ProducesResponseType(typeof(IReadOnlyList<HelperResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<HelperResponseDto>>> Helpers([FromQuery] StaffQuery query, CancellationToken ct)
        => Ok(await _staff.GetHelpersAsync(query, ct));

    [HttpGet("helpers/{id:int}")]
    [ProducesResponseType(typeof(HelperResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HelperResponseDto>> Helper(int id, CancellationToken ct)
        => Ok(await _staff.GetHelperByIdAsync(id, ct) ?? throw new NotFoundException($"Helper {id} was not found."));
}
