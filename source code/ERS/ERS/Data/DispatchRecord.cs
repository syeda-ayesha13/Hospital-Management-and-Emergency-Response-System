
namespace ERS.Data
{
    public class DispatchRecord
    {
        public int DispatchId { get; set; }
        public int EmergencyId { get; set; }
        public int UnitId { get; set; }
        public int NurseId { get; set; }
        public int HelperId { get; set; }
        public int OriginLocationId { get; set; }

        public string RouteToScene { get; set; } = string.Empty;
        public decimal DistanceToSceneKm { get; set; }

        public string RouteToHospital { get; set; } = string.Empty;
        public decimal DistanceToHospitalKm { get; set; }

        public DateTime AssignedAt { get; set; }
        public DateTime? DepartedAt { get; set; }
        public DateTime? ArrivedSceneAt { get; set; }
        public DateTime? LeftSceneAt { get; set; }
        public DateTime? ArrivedHospitalAt { get; set; }
        public DateTime? LeftHospitalAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
