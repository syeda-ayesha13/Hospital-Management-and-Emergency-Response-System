
using ERS.Core.Models;
using ERS.DTOs;
using ERS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers;

[ApiController]
[Route("api/medical-records")]
public sealed class MedicalRecordsController : ControllerBase
{
    private readonly IMedicalRecordService _medicalRecords;

    public MedicalRecordsController(
        IMedicalRecordService medicalRecords)
    {
        _medicalRecords = medicalRecords;
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin + "," + Roles.Doctor + "," + Roles.Nurse)]
    public async Task<ActionResult<IReadOnlyList<MedicalRecordResponseDto>>> GetAll(
        CancellationToken ct)
    {
        return Ok(await _medicalRecords.GetAllAsync(ct));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.Doctor)]
    public async Task<ActionResult<MedicalRecordResponseDto>> GetById(
        int id, CancellationToken ct)
    {
        var record = await _medicalRecords.GetByIdAsync(id, ct);

        if (record is null)
            return NotFound();

        return Ok(record);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Doctor)]
    public async Task<ActionResult<MedicalRecordResponseDto>> Create(
        [FromBody] CreateMedicalRecordDto dto,
        CancellationToken ct)
    {
        var created = await _medicalRecords.CreateAsync(dto, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.RecordId },
            created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Doctor)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateMedicalRecordDto dto,
        CancellationToken ct)
    {
        var updated = await _medicalRecords.UpdateAsync(id, dto, ct);

        if (!updated)
            return NotFound();

        return NoContent();
    }
}
