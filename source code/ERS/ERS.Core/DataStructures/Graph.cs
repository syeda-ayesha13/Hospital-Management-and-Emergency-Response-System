
namespace ERS.Core.DataStructures
{
    public class RoadEdge
    {
        public int Destination { get; set; }
        public double Distance { get; set; }

        public RoadEdge(int destination, double distance)
        {
            Destination = destination;
            Distance = distance;
        }
    }

    public class Graph
    {
        private readonly Dictionary<int, List<RoadEdge>> adjacencyList = new();

        public void AddLocation(int locationId)
        {
            if (!adjacencyList.ContainsKey(locationId))
            {
                adjacencyList[locationId] = new List<RoadEdge>();
            }
        }

        // Adds a one-way road
        public void AddDirectedRoad(int from, int to, double distance)
        {
            if (distance < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(distance),
                    "Road distance cannot be negative."
                );
            }

            AddLocation(from);
            AddLocation(to);

            adjacencyList[from].Add(new RoadEdge(to, distance));
        }

        // Adds a two-way road
        public void AddUndirectedRoad(int location1, int location2, double distance)
        {
            AddDirectedRoad(location1, location2, distance);
            AddDirectedRoad(location2, location1, distance);
        }

        public IReadOnlyList<RoadEdge> GetNeighbors(int locationId)
        {
            if (!adjacencyList.ContainsKey(locationId))
            {
                throw new KeyNotFoundException(
                    $"Location {locationId} does not exist."
                );
            }

            return adjacencyList[locationId];
        }

        public bool ContainsLocation(int locationId)
        {
            return adjacencyList.ContainsKey(locationId);
        }
    }
}
