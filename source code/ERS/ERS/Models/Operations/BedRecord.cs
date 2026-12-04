namespace ERS.Models.Operations
{
    public class BedRecord
    {
        public int Admission_Id { get; set; }
        public int Bed_No { get; set; }
        public int Patient_Id { get; set; }
        public int Nurse_Id { get; set; }
        public int Helper_Id { get; set; }
        public DateOnly Admission_Date { get; set; }
        public DateOnly? Discharge_Date { get; set; }
        public int Amount { get; set; }
        public string Mode_Of_Payment { get; set; } = string.Empty;
    }
}