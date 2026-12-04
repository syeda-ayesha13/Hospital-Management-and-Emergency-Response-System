namespace ERS.Data
{
    public class EmergencyStatusHistory
    {
        public int HistoryId { get; set; }
        public int EmergencyId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime RecordedAt { get; set; }
    }
}