
using ERS.Data;
using ERS.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERS.Controllers
{
    [ApiController]
    [Route("api/dispatch")]
    public class DispatchController : ControllerBase
    {
        private readonly HMERSDbContext _context;

        public DispatchController(HMERSDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDispatches()
        {
            var dispatches = await _context.Dispatches
                .OrderByDescending(d => d.AssignedAt)
                .Select(d => new DispatchListDto
                {
                    DispatchId = d.DispatchId,
                    EmergencyId = d.EmergencyId,
                    UnitId = d.UnitId,
                    AssignedAt = d.AssignedAt,
                    ArrivedSceneAt = d.ArrivedSceneAt,
                    CompletedAt = d.CompletedAt
                })
                .ToListAsync();

            return Ok(dispatches);
        }

        [HttpPost("event")]
        public async Task<IActionResult> UpdateDispatchEvent(
            [FromBody] DispatchEventDto request)
        {
            var dispatch = await _context.Dispatches
                .FirstOrDefaultAsync(d => d.DispatchId == request.DispatchId);

            if (dispatch == null)
                return NotFound("Dispatch not found.");

            var eventTime = DateTime.Now;

            switch (request.EventType?.Trim().ToLower())
            {
                case "departed":
                    if (dispatch.DepartedAt != null)
                        return Conflict("Departure already recorded.");

                    dispatch.DepartedAt = eventTime;
                    break;

                case "arrivedscene":
                    if (dispatch.DepartedAt == null)
                        return BadRequest("Ambulance must depart first.");

                    if (dispatch.ArrivedSceneAt != null)
                        return Conflict("Scene arrival already recorded.");

                    dispatch.ArrivedSceneAt = eventTime;
                    break;

                case "leftscene":
                    if (dispatch.ArrivedSceneAt == null)
                        return BadRequest("Ambulance must arrive at the scene first.");

                    if (dispatch.LeftSceneAt != null)
                        return Conflict("Scene departure already recorded.");

                    dispatch.LeftSceneAt = eventTime;
                    break;

                case "arrivedhospital":
                    if (dispatch.LeftSceneAt == null)
                        return BadRequest("Ambulance must leave the scene first.");

                    if (dispatch.ArrivedHospitalAt != null)
                        return Conflict("Hospital arrival already recorded.");

                    dispatch.ArrivedHospitalAt = eventTime;
                    break;

                case "lefthospital":
                    if (dispatch.ArrivedHospitalAt == null)
                        return BadRequest("Ambulance must arrive at the hospital first.");

                    if (dispatch.LeftHospitalAt != null)
                        return Conflict("Hospital departure already recorded.");

                    dispatch.LeftHospitalAt = eventTime;
                    break;

                case "completed":
                    if (dispatch.LeftHospitalAt == null)
                        return BadRequest("Dispatch must leave the hospital before completion.");

                    if (dispatch.CompletedAt != null)
                        return Conflict("Dispatch already completed.");

                    dispatch.CompletedAt = eventTime;
                    break;

                default:
                    return BadRequest("Invalid event type.");
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Dispatch event recorded successfully.",
                dispatchId = dispatch.DispatchId,
                eventType = request.EventType,
                recordedAt = eventTime
            });
        }
    }
}
