using ERS.Core.Models;
using ERS.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers
{
    public record ScheduleFollowUpRequest(DateTime? NextVisitDate);

    [ApiController]
    [Route("api/medical-records")]
    public class MedicalRecordsController : ControllerBase
    {
        private readonly IMedicalRecordService _medicalRecords;

        public MedicalRecordsController(IMedicalRecordService medicalRecords)
        {
            _medicalRecords = medicalRecords;
        }

        [HttpGet]
        public ActionResult<IReadOnlyList<MedicalRecord>> GetAll(
            [FromQuery] int? patientId,
            [FromQuery] int? doctorId,
            [FromQuery] string? diagnosis,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] bool? followUpRequired)
        {
            var filter = new MedicalRecordFilter(patientId, doctorId, diagnosis, fromDate, toDate, followUpRequired);
            return Ok(_medicalRecords.GetAll(filter));
        }

        [HttpGet("{id:int}")]
        public ActionResult<MedicalRecord> GetById(int id)
        {
            MedicalRecord? record = _medicalRecords.GetById(id);
            return record is null
                ? NotFound(new { error = $"Medical record {id} was not found." })
                : Ok(record);
        }

        [HttpGet("patient/{patientId:int}")]
        public ActionResult<IReadOnlyList<MedicalRecord>> GetPatientHistory(int patientId)
        {
            return Execute(() => _medicalRecords.GetPatientHistory(patientId));
        }

        [HttpGet("doctor/{doctorId:int}")]
        public ActionResult<IReadOnlyList<MedicalRecord>> GetDoctorRecords(
            int doctorId,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate)
        {
            return Execute(() => _medicalRecords.GetDoctorRecords(doctorId, fromDate, toDate));
        }

        [HttpGet("follow-ups")]
        public ActionResult<IReadOnlyList<MedicalRecord>> GetUpcomingFollowUps([FromQuery] DateTime? asOfDate)
        {
            return Ok(_medicalRecords.GetUpcomingFollowUps(asOfDate));
        }

        [HttpGet("summary")]
        public ActionResult<MedicalRecordSummary> GetSummary()
        {
            return Ok(_medicalRecords.GetSummary());
        }

        [HttpPost]
        public ActionResult<MedicalRecord> Create([FromBody] CreateMedicalRecordRequest request)
        {
            try
            {
                MedicalRecord created = _medicalRecords.Create(request);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return MapDomainException(ex);
            }
        }

        [HttpPut("{id:int}")]
        public ActionResult<MedicalRecord> Update(int id, [FromBody] UpdateMedicalRecordRequest request)
        {
            return Execute(() => _medicalRecords.Update(id, request));
        }

        [HttpPatch("{id:int}/vitals")]
        public ActionResult<MedicalRecord> UpdateVitals(int id, [FromBody] UpdateVitalsRequest request)
        {
            return Execute(() => _medicalRecords.UpdateVitals(id, request));
        }

        [HttpPut("{id:int}/follow-up")]
        public ActionResult<MedicalRecord> ScheduleFollowUp(int id, [FromBody] ScheduleFollowUpRequest request)
        {
            return Execute(() => _medicalRecords.ScheduleFollowUp(id, request.NextVisitDate));
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _medicalRecords.Delete(id);
                return NoContent();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return MapDomainException(ex);
            }
        }

        private ActionResult<T> Execute<T>(Func<T> action)
        {
            try
            {
                return Ok(action());
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return MapDomainException(ex);
            }
        }

        private ActionResult MapDomainException(Exception ex) => ex switch
        {
            KeyNotFoundException => NotFound(new { error = ex.Message }),
            ArgumentException => BadRequest(new { error = ex.Message }),
            InvalidOperationException => Conflict(new { error = ex.Message }),
            _ => StatusCode(500, new { error = ex.Message })
        };
    }
}
