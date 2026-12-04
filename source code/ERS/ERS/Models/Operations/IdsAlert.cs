namespace ERS.Models.Operations
{
    public class IdsAlert
    {
        public int IdsAlert_Id { get; set; }
        public string Source_Ip { get; set; } = string.Empty;
        public string Event_Type { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Detected_At { get; set; }
        public DateTime? Resolved_At { get; set; }
    }
}