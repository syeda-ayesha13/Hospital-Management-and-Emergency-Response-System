
namespace ERS.Data
{
    public class EmergencyRecord
    {
        public int EmergencyId { get; set; }
        public int PatientId { get; set; }
        public int LocationId { get; set; }
        public int? DoctorId { get; set; }

        public string EmergencyType { get; set; } = string.Empty;
        public int SeverityLevel { get; set; }
        public int PriorityScore { get; set; }

        public string? RequiredUnitType { get; set; }
        public string ArrivalMode { get; set; } = string.Empty;

        public DateTime ReportedAt { get; set; }
        public string Status { get; set; } = string.Empty;

        public string? Disposition { get; set; }
        public DateTime? ClosedAt { get; set; }
        public int? AdmissionId { get; set; }
    }
}
