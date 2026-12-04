
namespace ERS.DTOs
{
    public class CreateEmergencyDto
    {
        public int PatientId { get; set; }
        public int LocationId { get; set; }
        public string EmergencyType { get; set; } = string.Empty;
        public int SeverityLevel { get; set; }
        public string? RequiredUnitType { get; set; }
        public string ArrivalMode { get; set; } = string.Empty;
    }
}
