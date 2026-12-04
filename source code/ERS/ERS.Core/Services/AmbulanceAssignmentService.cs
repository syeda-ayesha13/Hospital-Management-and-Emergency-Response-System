
using ERS.Core.Models;

namespace ERS.Core.Services
{
    public class AmbulanceAssignmentService
    {
        private readonly RouteService _routeService;

        public AmbulanceAssignmentService(RouteService routeService)
        {
            _routeService = routeService;
        }

        public (AmbulanceCandidate? Ambulance, List<int> Path, double Distance)
            FindNearestAmbulance(
                List<AmbulanceCandidate> ambulances,
                int emergencyLocationId)
        {
            AmbulanceCandidate? nearestAmbulance = null;
            List<int> shortestPath = new();
            double shortestDistance = double.PositiveInfinity;

            foreach (var ambulance in ambulances)
            {
                if (!ambulance.IsAvailable)
                    continue;

                var route = _routeService.GetShortestRoute(
                    ambulance.CurrentLocationId,
                    emergencyLocationId
                );

                if (route.Distance < shortestDistance)
                {
                    shortestDistance = route.Distance;
                    nearestAmbulance = ambulance;
                    shortestPath = route.Path;
                }
            }

            return (nearestAmbulance, shortestPath, shortestDistance);
        }
    }
}
