namespace ERS.DTOs
{
    public class EmergencyRequestDto
    {
        public int? PatientId { get; set; }

        public CreateTemporaryPatientDto? NewPatient { get; set; }

        public string ReporterName { get; set; } = string.Empty;
        public long ContactNo { get; set; }

        public int LocationId { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
    }
}