using ERS.Core.Models;
using ERS.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers
{
    public record RescheduleAppointmentRequest(DateTime NewDate, int? NewDoctorId = null);

    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointments;

        public AppointmentsController(IAppointmentService appointments)
        {
            _appointments = appointments;
        }

        [HttpGet]
        public ActionResult<IReadOnlyList<Appointment>> GetAll(
            [FromQuery] int? patientId,
            [FromQuery] int? doctorId,
            [FromQuery] AppointmentStatus? status,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] AppointmentMode? mode)
        {
            var filter = new AppointmentFilter(patientId, doctorId, status, fromDate, toDate, mode);
            return Ok(_appointments.GetAll(filter));
        }

        [HttpGet("{id:int}")]
        public ActionResult<Appointment> GetById(int id)
        {
            Appointment? appointment = _appointments.GetById(id);
            return appointment is null
                ? NotFound(new { error = $"Appointment {id} was not found." })
                : Ok(appointment);
        }

        [HttpGet("doctor/{doctorId:int}")]
        public ActionResult<IReadOnlyList<Appointment>> GetDoctorSchedule(int doctorId, [FromQuery] DateTime? date)
        {
            return Execute(() => _appointments.GetDoctorSchedule(doctorId, date ?? DateTime.Today));
        }

        [HttpGet("patient/{patientId:int}")]
        public ActionResult<IReadOnlyList<Appointment>> GetPatientHistory(int patientId)
        {
            return Execute(() => _appointments.GetPatientHistory(patientId));
        }

        [HttpGet("summary")]
        public ActionResult<AppointmentSummary> GetSummary()
        {
            return Ok(_appointments.GetSummary());
        }

        [HttpPost]
        public ActionResult<Appointment> Book([FromBody] BookAppointmentRequest request)
        {
            try
            {
                Appointment created = _appointments.Book(request);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return MapDomainException(ex);
            }
        }

        [HttpPut("{id:int}/reschedule")]
        public ActionResult<Appointment> Reschedule(int id, [FromBody] RescheduleAppointmentRequest request)
        {
            return Execute(() => _appointments.Reschedule(id, request.NewDate, request.NewDoctorId));
        }

        [HttpPost("{id:int}/complete")]
        public ActionResult<Appointment> Complete(int id)
        {
            return Execute(() => _appointments.UpdateStatus(id, AppointmentStatus.Completed));
        }

        [HttpPost("{id:int}/cancel")]
        public ActionResult<Appointment> Cancel(int id)
        {
            return Execute(() => _appointments.UpdateStatus(id, AppointmentStatus.Cancelled));
        }

        [HttpPost("{id:int}/no-show")]
        public ActionResult<Appointment> MarkNoShow(int id)
        {
            return Execute(() => _appointments.UpdateStatus(id, AppointmentStatus.NoShow));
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
