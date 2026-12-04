namespace ERS.DTOs
{
    public class DispatchListDto
    {
        public int DispatchId { get; set; }
        public int EmergencyId { get; set; }
        public int UnitId { get; set; }
        public DateTime AssignedAt { get; set; }
        public DateTime? ArrivedSceneAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}