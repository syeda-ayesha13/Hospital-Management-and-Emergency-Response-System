using ERS.Core.Models;

namespace ERS.Core.Services
{
    /// <summary>
    /// Thread-safe in-memory implementation of <see cref="IAppointmentService"/>.
    /// </summary>
    public class AppointmentService : IAppointmentService
    {
        private readonly object _sync = new();
        private readonly Dictionary<int, Appointment> _appointments = new();
        private int _nextId;

        public AppointmentService(int startingId = 1)
        {
            if (startingId <= 0)
                throw new ArgumentOutOfRangeException(nameof(startingId), "Starting ID must be positive.");

            _nextId = startingId;
        }

        public Appointment Book(BookAppointmentRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            lock (_sync)
            {
                EnsureNoConflict(request.DoctorId, request.PatientId, request.AppointmentDate, excludeAppointmentId: null);

                int id = _nextId;
                var appointment = new Appointment(
                    id,
                    request.PatientId,
                    request.DoctorId,
                    request.Reason,
                    request.AppointmentDate,
                    request.PaymentAmount,
                    request.PaymentMode,
                    request.Mode);

                // Advance ID only after constructor validation succeeds.
                _nextId++;
                _appointments[id] = appointment;
                return appointment;
            }
        }

        public Appointment? GetById(int id)
        {
            lock (_sync)
            {
                return _appointments.GetValueOrDefault(id);
            }
        }

        public IReadOnlyList<Appointment> GetAll(AppointmentFilter? filter = null)
        {
            lock (_sync)
            {
                IEnumerable<Appointment> query = _appointments.Values;

                if (filter is not null)
                {
                    if (filter.PatientId.HasValue)
                        query = query.Where(a => a.PatientId == filter.PatientId.Value);
                    if (filter.DoctorId.HasValue)
                        query = query.Where(a => a.DoctorId == filter.DoctorId.Value);
                    if (filter.Status.HasValue)
                        query = query.Where(a => a.Status == filter.Status.Value);
                    if (filter.FromDate.HasValue)
                        query = query.Where(a => a.AppointmentDate >= filter.FromDate.Value);
                    if (filter.ToDate.HasValue)
                        query = query.Where(a => a.AppointmentDate <= filter.ToDate.Value);
                    if (filter.Mode.HasValue)
                        query = query.Where(a => a.Mode == filter.Mode.Value);
                }

                return query
                    .OrderBy(a => a.AppointmentDate)
                    .ThenBy(a => a.Id)
                    .ToList();
            }
        }

        public IReadOnlyList<Appointment> GetDoctorSchedule(int doctorId, DateTime date)
        {
            if (doctorId <= 0)
                throw new ArgumentOutOfRangeException(nameof(doctorId), "Doctor ID must be positive.");

            DateTime startOfDay = date.Date;
            DateTime endOfDay = startOfDay.AddDays(1).AddTicks(-1);
            return GetAll(new AppointmentFilter(DoctorId: doctorId, FromDate: startOfDay, ToDate: endOfDay));
        }

        public IReadOnlyList<Appointment> GetPatientHistory(int patientId)
        {
            if (patientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(patientId), "Patient ID must be positive.");

            return GetAll(new AppointmentFilter(PatientId: patientId));
        }

        public Appointment Reschedule(int id, DateTime newDate, int? newDoctorId = null)
        {
            lock (_sync)
            {
                Appointment appointment = GetRequired(id);
                int targetDoctorId = newDoctorId ?? appointment.DoctorId;

                if (appointment.Status == AppointmentStatus.Scheduled)
                    EnsureNoConflict(targetDoctorId, appointment.PatientId, newDate, excludeAppointmentId: id);

                appointment.Reschedule(newDate, newDoctorId);
                return appointment;
            }
        }

        public Appointment UpdateStatus(int id, AppointmentStatus status)
        {
            lock (_sync)
            {
                Appointment appointment = GetRequired(id);
                appointment.TransitionTo(status);
                return appointment;
            }
        }

        public AppointmentSummary GetSummary()
        {
            lock (_sync)
            {
                int total = _appointments.Count;
                int scheduled = 0, completed = 0, cancelled = 0, noShow = 0;
                decimal revenue = 0m;

                foreach (var a in _appointments.Values)
                {
                    switch (a.Status)
                    {
                        case AppointmentStatus.Scheduled:
                            scheduled++;
                            break;
                        case AppointmentStatus.Completed:
                            completed++;
                            revenue += a.PaymentAmount;
                            break;
                        case AppointmentStatus.Cancelled:
                            cancelled++;
                            break;
                        case AppointmentStatus.NoShow:
                            noShow++;
                            break;
                    }
                }

                double noShowRate = total == 0 ? 0.0 : Math.Round((double)noShow / total * 100.0, 2);

                return new AppointmentSummary(
                    total,
                    scheduled,
                    completed,
                    cancelled,
                    noShow,
                    revenue,
                    noShowRate);
            }
        }

        private Appointment GetRequired(int id)
        {
            if (!_appointments.TryGetValue(id, out Appointment? appointment))
                throw new KeyNotFoundException($"Appointment {id} was not found.");

            return appointment;
        }

        private void EnsureNoConflict(int doctorId, int patientId, DateTime appointmentDate, int? excludeAppointmentId)
        {
            foreach (var existing in _appointments.Values)
            {
                if (existing.Status != AppointmentStatus.Scheduled)
                    continue;
                if (excludeAppointmentId.HasValue && existing.Id == excludeAppointmentId.Value)
                    continue;
                if (existing.AppointmentDate != appointmentDate)
                    continue;

                if (existing.DoctorId == doctorId)
                    throw new InvalidOperationException(
                        $"Doctor {doctorId} already has a scheduled appointment at {appointmentDate:yyyy-MM-dd HH:mm}.");

                if (existing.PatientId == patientId)
                    throw new InvalidOperationException(
                        $"Patient {patientId} already has a scheduled appointment at {appointmentDate:yyyy-MM-dd HH:mm}.");
            }
        }
    }
}
