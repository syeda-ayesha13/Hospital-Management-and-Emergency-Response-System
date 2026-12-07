
using ERS.Core.Models;
using ERS.DTOs;
using ERS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers;

[ApiController]
[Route("api/appointments")]
public sealed class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointments;

    public AppointmentsController(IAppointmentService appointments)
    {
        _appointments = appointments;
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin + "," + Roles.Receptionist + "," + Roles.Doctor)]
    public async Task<ActionResult<IReadOnlyList<AppointmentResponseDto>>> GetAll(
        CancellationToken ct)
    {
        return Ok(await _appointments.GetAllAsync(ct));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.Receptionist + "," + Roles.Doctor)]
    public async Task<ActionResult<AppointmentResponseDto>> GetById(
        int id, CancellationToken ct)
    {
        var appointment = await _appointments.GetByIdAsync(id, ct);

        if (appointment is null)
            return NotFound();

        return Ok(appointment);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin + "," + Roles.Receptionist)]
    public async Task<ActionResult<AppointmentResponseDto>> Create(
        [FromBody] CreateAppointmentDto dto,
        CancellationToken ct)
    {
        var created = await _appointments.CreateAsync(dto, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.AppointmentId },
            created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.Receptionist)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateAppointmentDto dto,
        CancellationToken ct)
    {
        var updated = await _appointments.UpdateAsync(id, dto, ct);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:int}/cancel")]
    [Authorize(Roles = Roles.Admin + "," + Roles.Receptionist)]
    public async Task<IActionResult> Cancel(
        int id, CancellationToken ct)
    {
        var cancelled = await _appointments.CancelAsync(id, ct);

        if (!cancelled)
            return NotFound();

        return NoContent();
    }
}
