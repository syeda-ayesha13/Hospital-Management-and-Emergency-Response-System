using ERS.Core.Models;
using ERS.DTOs;
using ERS.Middleware;
using ERS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers;

/// <summary>
/// Patients. Every role can read (each sees its own role-based view); only Admin and Receptionist
/// can register or update. Temporary patients are created in-process only (no route here).
/// </summary>
[ApiController]
[Route("api/patients")]
[Authorize(Roles = Roles.AllStaffRoles)]
public sealed class PatientsController : ControllerBase
{
    private readonly IPatientService _patients;

    public PatientsController(IPatientService patients) => _patients = patients;

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PatientResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResult<PatientResponseDto>>> Search([FromQuery] PatientQuery query, CancellationToken ct)
        => Ok(await _patients.SearchAsync(query, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PatientResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PatientResponseDto>> GetById(int id, CancellationToken ct)
        => Ok(await _patients.GetByIdAsync(id, ct) ?? throw new NotFoundException($"Patient {id} was not found."));

    [HttpPost]
    [Authorize(Roles = Roles.PatientWriterRoles)]
    [ProducesResponseType(typeof(PatientResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PatientResponseDto>> Create([FromBody] CreatePatientDto dto, CancellationToken ct)
    {
        var created = await _patients.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.PatientId }, created);
    }

    /// <summary>Full update (complete record required). A temporary patient becomes permanent.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.PatientWriterRoles)]
    [ProducesResponseType(typeof(PatientResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PatientResponseDto>> Update(int id, [FromBody] UpdatePatientDto dto, CancellationToken ct)
        => Ok(await _patients.UpdateAsync(id, dto, ct) ?? throw new NotFoundException($"Patient {id} was not found."));
}
