using ERS.Core.Models;
using ERS.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers
{
    public record UpdateSurgeryNotesRequest(string? Notes);

    [ApiController]
    [Route("api/surgery-records")]
    public class SurgeryRecordsController : ControllerBase
    {
        private readonly ISurgeryRecordService _surgeries;

        public SurgeryRecordsController(ISurgeryRecordService surgeries)
        {
            _surgeries = surgeries;
        }

        [HttpGet]
        public ActionResult<IReadOnlyList<SurgeryRecord>> GetAll(
            [FromQuery] int? patientId,
            [FromQuery] int? surgeonId,
            [FromQuery] int? nurseId,
            [FromQuery] int? helperId,
            [FromQuery] int? roomNo,
            [FromQuery] string? surgeryType,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate)
        {
            var filter = new SurgeryRecordFilter(
                patientId,
                surgeonId,
                nurseId,
                helperId,
                roomNo,
                surgeryType,
                fromDate,
                toDate);
            return Ok(_surgeries.GetAll(filter));
        }

        [HttpGet("{id:int}")]
        public ActionResult<SurgeryRecord> GetById(int id)
        {
            SurgeryRecord? record = _surgeries.GetById(id);
            return record is null
                ? NotFound(new { error = $"Surgery record {id} was not found." })
                : Ok(record);
        }

        [HttpGet("patient/{patientId:int}")]
        public ActionResult<IReadOnlyList<SurgeryRecord>> GetPatientHistory(int patientId)
        {
            return Execute(() => _surgeries.GetPatientHistory(patientId));
        }

        [HttpGet("surgeon/{surgeonId:int}")]
        public ActionResult<IReadOnlyList<SurgeryRecord>> GetSurgeonSchedule(int surgeonId, [FromQuery] DateTime? date)
        {
            return Execute(() => _surgeries.GetSurgeonSchedule(surgeonId, date ?? DateTime.Today));
        }

        [HttpGet("room/{roomNo:int}")]
        public ActionResult<IReadOnlyList<SurgeryRecord>> GetRoomSchedule(int roomNo, [FromQuery] DateTime? date)
        {
            return Execute(() => _surgeries.GetRoomSchedule(roomNo, date ?? DateTime.Today));
        }

        [HttpGet("summary")]
        public ActionResult<SurgeryRecordSummary> GetSummary()
        {
            return Ok(_surgeries.GetSummary());
        }

        [HttpPost]
        public ActionResult<SurgeryRecord> Create([FromBody] CreateSurgeryRecordRequest request)
        {
            try
            {
                SurgeryRecord created = _surgeries.Create(request);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return MapDomainException(ex);
            }
        }

        [HttpPut("{id:int}")]
        public ActionResult<SurgeryRecord> Update(int id, [FromBody] UpdateSurgeryRecordRequest request)
        {
            return Execute(() => _surgeries.Update(id, request));
        }

        [HttpPut("{id:int}/reschedule")]
        public ActionResult<SurgeryRecord> Reschedule(int id, [FromBody] RescheduleSurgeryRequest request)
        {
            return Execute(() => _surgeries.Reschedule(id, request));
        }

        [HttpPatch("{id:int}/notes")]
        public ActionResult<SurgeryRecord> UpdateNotes(int id, [FromBody] UpdateSurgeryNotesRequest request)
        {
            return Execute(() => _surgeries.UpdateNotes(id, request.Notes));
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _surgeries.Delete(id);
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
