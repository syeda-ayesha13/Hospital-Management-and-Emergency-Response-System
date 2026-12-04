
namespace ERS.Data
{
    public class EmergencyRequest
    {
        public int RequestId { get; set; }
        public string RequestStatus { get; set; } = "Submitted";
        public int PatientId { get; set; }
        public int? EmergencyId { get; set; }
        public string ReporterName { get; set; } = string.Empty;
        public long ContactNo { get; set; }
        public int LocationId { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime ReportedAt { get; set; }
    }
}
