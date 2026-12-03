namespace ERS.Core.Models
{
    /// <summary>
    /// Lifecycle status of a hospital appointment.
    /// </summary>
    public enum AppointmentStatus
    {
        Scheduled,
        Completed,
        Cancelled,
        NoShow
    }

    /// <summary>
    /// Payment method used for an appointment.
    /// </summary>
    public enum PaymentMode
    {
        Cash,
        Card,
        Insurance,
        DigitalWallet
    }

    /// <summary>
    /// Booking channel for an appointment.
    /// </summary>
    public enum AppointmentMode
    {
        InPerson,
        Call,
        Online
    }

    /// <summary>
    /// Represents a scheduled patient-doctor appointment and enforces valid status transitions.
    /// </summary>
    public class Appointment
    {
        public int Id { get; }
        public int PatientId { get; }
        public int DoctorId { get; private set; }
        public string Reason { get; private set; }
        public DateTime AppointmentDate { get; private set; }
        public decimal PaymentAmount { get; private set; }
        public PaymentMode PaymentMode { get; private set; }
        public AppointmentMode Mode { get; private set; }
        public AppointmentStatus Status { get; private set; }

        public Appointment(
            int id,
            int patientId,
            int doctorId,
            string reason,
            DateTime appointmentDate,
            decimal paymentAmount,
            PaymentMode paymentMode,
            AppointmentMode mode,
            AppointmentStatus status = AppointmentStatus.Scheduled)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Appointment ID must be positive.");
            if (patientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(patientId), "Patient ID must be positive.");
            if (doctorId <= 0)
                throw new ArgumentOutOfRangeException(nameof(doctorId), "Doctor ID must be positive.");
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Appointment reason is required.", nameof(reason));
            if (paymentAmount < 0)
                throw new ArgumentOutOfRangeException(nameof(paymentAmount), "Payment amount cannot be negative.");

            Id = id;
            PatientId = patientId;
            DoctorId = doctorId;
            Reason = reason.Trim();
            AppointmentDate = appointmentDate;
            PaymentAmount = paymentAmount;
            PaymentMode = paymentMode;
            Mode = mode;
            Status = status;
        }

        /// <summary>
        /// Updates the appointment date (and optionally the assigned doctor) while scheduled.
        /// </summary>
        public void Reschedule(DateTime newDate, int? newDoctorId = null)
        {
            EnsureScheduled("rescheduled");

            if (newDoctorId.HasValue)
            {
                if (newDoctorId.Value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(newDoctorId), "Doctor ID must be positive.");
                DoctorId = newDoctorId.Value;
            }

            AppointmentDate = newDate;
        }

        /// <summary>
        /// Transitions a scheduled appointment to a terminal status.
        /// </summary>
        public void TransitionTo(AppointmentStatus newStatus)
        {
            if (newStatus == AppointmentStatus.Scheduled)
                throw new InvalidOperationException("Cannot transition back to Scheduled; use Reschedule instead.");

            EnsureScheduled($"marked as {newStatus}");
            Status = newStatus;
        }

        private void EnsureScheduled(string actionDescription)
        {
            if (Status != AppointmentStatus.Scheduled)
                throw new InvalidOperationException(
                    $"Appointment {Id} cannot be {actionDescription} because its status is {Status}.");
        }
    }
}
