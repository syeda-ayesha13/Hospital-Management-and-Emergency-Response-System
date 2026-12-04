
namespace ERS.DTOs
{
    public class EmergencyListDto
    {
        public int EmergencyId { get; set; }
        public int PatientId { get; set; }
        public string EmergencyType { get; set; } = string.Empty;
        public int SeverityLevel { get; set; }
        public int PriorityScore { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime ReportedAt { get; set; }
    }
}
