
using ERS.Core.DataStructures;

namespace ERS.Core.Algorithms
{
    public class Dijkstra
    {
        public static (List<int> Path, double Distance) FindShortestPath(
            Graph graph,
            int start,
            int destination)
        {
            if (!graph.ContainsLocation(start) ||
                !graph.ContainsLocation(destination))
            {
                throw new ArgumentException("Invalid location.");
            }

            var distances = new Dictionary<int, double>();
            var previous = new Dictionary<int, int>();

            var queue = new PriorityQueue<int, double>();

            distances[start] = 0;
            queue.Enqueue(start, 0);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                if (current == destination)
                    break;

                foreach (var edge in graph.GetNeighbors(current))
                {
                    double newDistance =
                        distances[current] + edge.Distance;

                    if (!distances.ContainsKey(edge.Destination) ||
                        newDistance < distances[edge.Destination])
                    {
                        distances[edge.Destination] = newDistance;
                        previous[edge.Destination] = current;

                        queue.Enqueue(edge.Destination, newDistance);
                    }
                }
            }

            if (!distances.ContainsKey(destination))
                return (new List<int>(), double.PositiveInfinity);

            List<int> path = new List<int>();
            int location = destination;

            while (location != start)
            {
                path.Add(location);
                location = previous[location];
            }

            path.Add(start);
            path.Reverse();

            return (path, distances[destination]);
        }
    }
}
