
using ERS.Core.Algorithms;
using ERS.Core.DataStructures;
using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;
using ERS.Services;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ERS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmergencyController : ControllerBase
    {
        private readonly HMERSDbContext _context;
        private readonly EmergencyQueue _emergencyQueue;
        private readonly EmergencyPatientService _patientService;

        public EmergencyController(
            HMERSDbContext context,
            EmergencyQueue emergencyQueue,
            EmergencyPatientService patientService)
        {
            _context = context;
            _emergencyQueue = emergencyQueue;
            _patientService = patientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetEmergencies(
        int page = 1,
        int pageSize = 20)
        {
            if (page < 1 || pageSize < 1)
            {
                return BadRequest("Page and page size must be positive.");
            }

            pageSize = Math.Min(pageSize, 100);

            var query = _context.Emergencies
                .AsNoTracking()
                .OrderByDescending(e => e.ReportedAt);

            var totalRecords = await query.CountAsync();

            var emergencies = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmergencyListDto
                {
                    EmergencyId = e.EmergencyId,
                    PatientId = e.PatientId,
                    EmergencyType = e.EmergencyType,
                    SeverityLevel = e.SeverityLevel,
                    PriorityScore = e.PriorityScore,
                    Status = e.Status,
                    ReportedAt = e.ReportedAt
                })
                .ToListAsync();

            return Ok(new
            {
                page,
                pageSize,
                totalRecords,
                totalPages = (int)Math.Ceiling(
                    (double)totalRecords / pageSize
                ),
                data = emergencies
            });
        }

        [HttpGet("requests")]
        public async Task<IActionResult> GetEmergencyRequests(
    int page = 1,
    int pageSize = 20,
    CancellationToken ct = default)
        {
            if (page < 1 || pageSize < 1)
                return BadRequest("Page and page size must be positive.");

            pageSize = Math.Min(pageSize, 100);

            var query = _context.EmergencyRequests
            .AsNoTracking()
            .Where(r => r.EmergencyId == null)
            .OrderByDescending(r => r.ReportedAt);

            var totalRecords = await query.CountAsync(ct);

            var requests = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new
                {
                    r.RequestId,
                    r.PatientId,
                    r.ReporterName,
                    r.ContactNo,
                    r.LocationId,
                    r.ReportedAt,
                    r.RequestStatus,
                    r.EmergencyId
                })
                .ToListAsync(ct);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords,
                totalPages = (int)Math.Ceiling(
                    (double)totalRecords / pageSize),
                data = requests
            });
        }
        [HttpPost("requests")]
        public async Task<IActionResult> CreateEmergencyRequest(
            [FromBody] EmergencyRequestDto request,
            CancellationToken ct)
        {
            if (request.LocationId <= 0)
                return BadRequest("Valid Location ID is required.");

            if (string.IsNullOrWhiteSpace(request.ReporterName))
                return BadRequest("Reporter name is required.");

            if (request.ContactNo <= 0)
                return BadRequest("Valid contact number is required.");

            if (request.Latitude < -90 || request.Latitude > 90 ||
                request.Longitude < -180 || request.Longitude > 180)
                return BadRequest("Invalid latitude or longitude.");

            int patientId;

            try
            {
                // Existing patient
                if (request.PatientId.HasValue && request.PatientId.Value > 0)
                {
                    if (request.NewPatient != null)
                        return BadRequest(
                            "Provide either an existing Patient ID or new patient details.");

                    patientId = request.PatientId.Value;
                }
                // Create temporary patient
                else if (request.NewPatient != null)
                {
                    var patientDto = request.NewPatient with
                    {
                        ContactNo = request.ContactNo.ToString()
                    };

                    patientId = await _patientService.CreateTemporaryAsync(
                        patientDto, ct);
                }
                else
                {
                    return BadRequest(
                        "Provide an existing Patient ID or new patient details.");
                }

                var emergencyRequest = new EmergencyRequest
                {
                    RequestStatus = "Submitted",
                    PatientId = patientId,
                    ReporterName = request.ReporterName.Trim(),
                    ContactNo = request.ContactNo,
                    LocationId = request.LocationId,
                    Latitude = request.Latitude,
                    Longitude = request.Longitude,
                    ReportedAt = DateTime.Now
                };

                _context.EmergencyRequests.Add(emergencyRequest);
                await _context.SaveChangesAsync(ct);

                return Ok(new
                {
                    message = "Emergency request submitted successfully.",
                    requestId = emergencyRequest.RequestId,
                    patientId,
                    reportedAt = emergencyRequest.ReportedAt
                });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (DbUpdateException ex)
            {
                return BadRequest(new
                {
                    message = ex.GetBaseException().Message
                });
            }
        }

        [HttpPost("requests/{requestId}/triage")]
        public async Task<IActionResult> TriageEmergencyRequest(
    int requestId,
    [FromBody] TriageEmergencyRequestDto request,
    CancellationToken ct)
        {
            if (request.SeverityLevel < 1 || request.SeverityLevel > 5)
                return BadRequest("Severity must be between 1 and 5.");

            if (string.IsNullOrWhiteSpace(request.EmergencyType) ||
                string.IsNullOrWhiteSpace(request.ArrivalMode))
                return BadRequest("Emergency type and arrival mode are required.");

            var emergencyRequest = await _context.EmergencyRequests
                .FirstOrDefaultAsync(r => r.RequestId == requestId, ct);

            if (emergencyRequest == null)
                return NotFound("Emergency request not found.");

            if (emergencyRequest.EmergencyId.HasValue)
                return Conflict("This request has already been converted.");

            var reportedAt = DateTime.Now;

            var priorityScore = PriorityCalculator.Calculate(
                request.SeverityLevel, 0, 0);

            await using var transaction =
                await _context.Database.BeginTransactionAsync(ct);

            try
            {
                var emergency = new EmergencyRecord
                {
                    PatientId = emergencyRequest.PatientId,
                    LocationId = emergencyRequest.LocationId,
                    EmergencyType = request.EmergencyType.Trim(),
                    SeverityLevel = request.SeverityLevel,
                    PriorityScore = priorityScore,
                    RequiredUnitType = request.RequiredUnitType,
                    ArrivalMode = request.ArrivalMode.Trim(),
                    ReportedAt = reportedAt,
                    Status = "Pending"
                };

                _context.Emergencies.Add(emergency);

                await _context.SaveChangesAsync(ct);

                _context.EmergencyStatusHistories.Add(
                    new EmergencyStatusHistory
                    {
                        EmergencyId = emergency.EmergencyId,
                        Status = "Pending",
                        RecordedAt = reportedAt
                    });

                emergencyRequest.EmergencyId = emergency.EmergencyId;
                emergencyRequest.RequestStatus = "UnderTriage";

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                var entry = new ErEntry(
                    emergency.EmergencyId,
                    emergency.PatientId,
                    emergency.PriorityScore,
                    emergency.SeverityLevel,
                    emergency.ReportedAt
                );

                _emergencyQueue.Enqueue(entry);

                return Ok(new
                {
                    message = "Emergency request converted successfully.",
                    requestId = emergencyRequest.RequestId,
                    emergencyId = emergency.EmergencyId,
                    priorityScore,
                    status = emergency.Status
                });
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync(ct);
                return BadRequest(
                    "Could not convert request. Check the related patient and location records.");
            }
        }

        [HttpGet("db-test")]
        public async Task<IActionResult> TestDatabaseConnection()
        {
            bool connected = await _context.Database.CanConnectAsync();

            if (connected)
            {
                return Ok(new
                {
                    message = "Connected to HMERS database successfully."
                });
            }

            return StatusCode(503, new
            {
                message = "Could not connect to HMERS database."
            });
        }

        [HttpGet("{id}/history")]
        public async Task<IActionResult> GetEmergencyHistory(int id)
        {
            var history = await _context.EmergencyStatusHistories
                .AsNoTracking()
                .Where(h => h.EmergencyId == id)
                .OrderBy(h => h.RecordedAt)
                .Select(h => new
                {
                    h.Status,
                    h.RecordedAt
                })
                .ToListAsync();

            if (!history.Any())
                return NotFound("No history found for this emergency.");

            return Ok(new
            {
                emergencyId = id,
                history
            });
        }


        [HttpPost]
        public async Task<IActionResult> CreateEmergency(
            [FromBody] CreateEmergencyDto request)
        {
            if (request.PatientId <= 0 || request.LocationId <= 0)
                return BadRequest("Valid Patient ID and Location ID are required.");

            if (request.SeverityLevel < 1 || request.SeverityLevel > 5)
                return BadRequest("Severity must be between 1 and 5.");

            if (string.IsNullOrWhiteSpace(request.EmergencyType) ||
                string.IsNullOrWhiteSpace(request.ArrivalMode))
                return BadRequest("Emergency type and arrival mode are required.");

            var priorityScore = PriorityCalculator.Calculate(
                request.SeverityLevel,
                0,
                0
            );

            var emergency = new EmergencyRecord
            {
                PatientId = request.PatientId,
                LocationId = request.LocationId,
                EmergencyType = request.EmergencyType.Trim(),
                SeverityLevel = request.SeverityLevel,
                PriorityScore = priorityScore,
                RequiredUnitType = request.RequiredUnitType,
                ArrivalMode = request.ArrivalMode.Trim(),
                ReportedAt = DateTime.Now,
                Status = "Pending"
            };

            _context.Emergencies.Add(emergency);
            await _context.SaveChangesAsync();

            _context.EmergencyStatusHistories.Add(
                new EmergencyStatusHistory
                {
                    EmergencyId = emergency.EmergencyId,
                    Status = "Pending",
                    RecordedAt = DateTime.Now
                });

            await _context.SaveChangesAsync();
            var entry = new ErEntry(
            emergency.EmergencyId,
            emergency.PatientId,
            emergency.PriorityScore,
            emergency.SeverityLevel,
            emergency.ReportedAt
            );

            _emergencyQueue.Enqueue(entry);

            return Ok(new
            {
                message = "Emergency created successfully.",
                emergencyId = emergency.EmergencyId,
                priorityScore = emergency.PriorityScore,
                status = emergency.Status
            });
        }

        [HttpGet("queue")]
        public IActionResult GetNextEmergency()
        {
            if (_emergencyQueue.IsEmpty)
                return Ok(new
                {
                    message = "No emergencies in the queue."
                });

            var nextEmergency = _emergencyQueue.Peek();

            return Ok(new
            {
                emergencyId = nextEmergency.EmergencyId,
                patientId = nextEmergency.PatientId,
                severityLevel = nextEmergency.SeverityLevel,
                priorityScore = nextEmergency.PriorityScore,
                queueCount = _emergencyQueue.Count
            });
        }
        [HttpPost("process-next")]
        public async Task<IActionResult> ProcessNextEmergency()
        {
            if (_emergencyQueue.IsEmpty)
                return NotFound("No emergencies available to process.");

            var nextEmergency = _emergencyQueue.Peek();

            var emergency = await _context.Emergencies
                .FirstOrDefaultAsync(e =>
                    e.EmergencyId == nextEmergency.EmergencyId);

            if (emergency == null || emergency.Status != "Pending")
                return Conflict("Emergency is no longer pending.");

            emergency.Status = "InProgress";
            _context.EmergencyStatusHistories.Add(
    new EmergencyStatusHistory
    {
        EmergencyId = emergency.EmergencyId,
        Status = "InProgress",
        RecordedAt = DateTime.Now
    });

            await _context.SaveChangesAsync();

            _emergencyQueue.Dequeue();

            return Ok(new
            {
                message = "Emergency moved to InProgress.",
                emergencyId = emergency.EmergencyId,
                status = emergency.Status
            });
        }

    }
}
