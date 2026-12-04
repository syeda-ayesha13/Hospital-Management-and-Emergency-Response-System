namespace ERS.Models.Operations
{
    public class Ambulance
    {
        public int Unit_Id { get; set; }
        public string Unit_Code { get; set; } = string.Empty;
        public string Unit_Type { get; set; } = string.Empty;
        public int Dept_Id { get; set; }
        public int Base_Location_Id { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}