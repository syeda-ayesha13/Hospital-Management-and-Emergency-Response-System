namespace ERS.Models.Operations
{
    public class RoomRecord
    {
        public int Admission_Id { get; set; }
        public int Room_No { get; set; }
        public int Patient_Id { get; set; }
        public int Nurse_Id { get; set; }
        public int Helper_Id { get; set; }
        public DateTime Admission_Date { get; set; }
        public DateTime? Discharge_Date { get; set; }
        public int Amount { get; set; }
        public string Mode_Of_Payment { get; set; } = string.Empty;
    }
}