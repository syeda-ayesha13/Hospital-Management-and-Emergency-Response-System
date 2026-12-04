
using ERS.Core.Algorithms;
using ERS.Core.DataStructures;

namespace ERS.Core.Services
{
    public class RouteService
    {
        private readonly Graph _graph;

        public RouteService(Graph graph)
        {
            _graph = graph ?? throw new ArgumentNullException(nameof(graph));
        }

        public (List<int> Path, double Distance) GetShortestRoute(
            int startLocation,
            int destinationLocation)
        {
            return Dijkstra.FindShortestPath(
                _graph,
                startLocation,
                destinationLocation
            );
        }
    }
}
