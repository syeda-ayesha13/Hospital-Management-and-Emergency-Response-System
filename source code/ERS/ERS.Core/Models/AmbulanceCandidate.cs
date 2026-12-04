
namespace ERS.Core.Models
{
    public class AmbulanceCandidate
    {
        public int AmbulanceId { get; set; }

        public int CurrentLocationId { get; set; }

        public bool IsAvailable { get; set; }

        public AmbulanceCandidate(
            int ambulanceId,
            int currentLocationId,
            bool isAvailable)
        {
            AmbulanceId = ambulanceId;
            CurrentLocationId = currentLocationId;
            IsAvailable = isAvailable;
        }
    }
}
