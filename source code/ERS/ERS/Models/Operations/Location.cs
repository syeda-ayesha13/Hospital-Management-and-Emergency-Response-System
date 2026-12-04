namespace ERS.Models.Operations
{
    public class Location
    {
        public int Location_Id { get; set; }
        public string Location_Name { get; set; } = string.Empty;
        public string Location_Type { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
    }
}