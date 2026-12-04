
using ERS.Core.DataStructures;
using ERS.Core.Algorithms;
using Xunit;

namespace ERS.Tests.Algorithms
{
    public class DijkstraTests
    {
        [Fact]
        public void FindShortestPath_ShouldReturnShortestRoute()
        {
            Graph graph = new Graph();

            graph.AddUndirectedRoad(1, 2, 4);
            graph.AddUndirectedRoad(1, 3, 2);
            graph.AddUndirectedRoad(3, 2, 1);
            graph.AddUndirectedRoad(2, 4, 5);
            graph.AddUndirectedRoad(3, 4, 8);

            var result = Dijkstra.FindShortestPath(graph, 1, 4);

            Assert.Equal(new List<int> { 1, 3, 2, 4 }, result.Path);
            Assert.Equal(8, result.Distance);
        }

        [Fact]
        public void FindShortestPath_ShouldReturnInfinity_WhenNoRouteExists()
        {
            Graph graph = new Graph();

            graph.AddLocation(1);
            graph.AddLocation(2);

            var result = Dijkstra.FindShortestPath(graph, 1, 2);

            Assert.Empty(result.Path);
            Assert.Equal(double.PositiveInfinity, result.Distance);
        }

        [Fact]
        public void FindShortestPath_ShouldRejectInvalidLocation()
        {
            Graph graph = new Graph();
            graph.AddLocation(1);

            Assert.Throws<ArgumentException>(() =>
                Dijkstra.FindShortestPath(graph, 1, 99));
        }
        [Fact]
        public void FindShortestPath_ShouldReturnZero_WhenStartEqualsDestination()
        {
            Graph graph = new Graph();
            graph.AddLocation(1);

            var result = Dijkstra.FindShortestPath(graph, 1, 1);

            Assert.Equal(new List<int> { 1 }, result.Path);
            Assert.Equal(0, result.Distance);
        }
    }
}
