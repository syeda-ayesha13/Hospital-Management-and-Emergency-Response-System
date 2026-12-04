namespace ERS.Models.Operations
{
    public class Road
    {
        public int Road_Id { get; set; }
        public int From_Location_Id { get; set; }
        public int To_Location_Id { get; set; }
        public decimal Distance_Km { get; set; }
        public int Travel_Time_Min { get; set; }
        public string Road_Type { get; set; } = string.Empty;
    }
}