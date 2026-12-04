using ERS.Core.Models;
using ERS.Core.Services;
using ERS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERS.Controllers
{
    [ApiController]
    [Route("api/ambulances")]
    public class AmbulanceController : ControllerBase
    {
        private readonly AmbulanceAssignmentService _assignmentService;
        private readonly HMERSDbContext _context;

        public AmbulanceController(
            AmbulanceAssignmentService assignmentService,
            HMERSDbContext context)
        {
            _assignmentService = assignmentService;
            _context = context;
        }

        [HttpPost("assign/{emergencyId}")]
        public async Task<IActionResult> AssignAmbulance(int emergencyId)
        {
            var emergency = await _context.Emergencies
                .FirstOrDefaultAsync(e => e.EmergencyId == emergencyId);

            if (emergency == null)
                return NotFound("Emergency not found.");

            if (emergency.Status != "InProgress")
                return BadRequest("Emergency must be InProgress before ambulance assignment.");

            var ambulances = new List<AmbulanceCandidate>
            {
                new AmbulanceCandidate(101, 1, true),
                new AmbulanceCandidate(102, 4, true),
                new AmbulanceCandidate(103, 2, false)
            };

            try
            {
                var result = _assignmentService.FindNearestAmbulance(
                    ambulances,
                    emergency.LocationId
                );

                if (result.Ambulance == null)
                    return NotFound("No available ambulance with a reachable route.");

                return Ok(new
                {
                    emergencyId = emergency.EmergencyId,
                    ambulanceId = result.Ambulance.AmbulanceId,
                    emergencyLocationId = emergency.LocationId,
                    route = result.Path,
                    distance = result.Distance
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}