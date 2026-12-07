
namespace ERS.Data
{
    public class AppointmentRecord
    {
        public int AppointmentId { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public string Reason { get; set; } = string.Empty;

        public DateOnly AppointmentDate { get; set; }

        public int PaymentAmount { get; set; }

        public string ModeOfPayment { get; set; } = string.Empty;

        public string ModeOfAppointment { get; set; } = string.Empty;

        public string AppointmentStatus { get; set; } = string.Empty;
    }
}
