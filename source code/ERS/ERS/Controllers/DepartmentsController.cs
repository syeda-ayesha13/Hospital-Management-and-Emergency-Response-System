using ERS.Core.Models;
using ERS.DTOs;
using ERS.Middleware;
using ERS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers;

[ApiController]
[Route("api/departments")]
[Authorize(Roles = Roles.AllStaffRoles)]
public sealed class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departments;

    public DepartmentsController(IDepartmentService departments) => _departments = departments;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DepartmentResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<DepartmentResponseDto>>> GetAll(CancellationToken ct)
        => Ok(await _departments.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DepartmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DepartmentResponseDto>> GetById(int id, CancellationToken ct)
        => Ok(await _departments.GetByIdAsync(id, ct) ?? throw new NotFoundException($"Department {id} was not found."));
}
