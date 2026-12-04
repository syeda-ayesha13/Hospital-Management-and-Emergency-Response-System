
using ERS.Core.DataStructures;
using ERS.Core.Services;
using Xunit;

namespace ERS.Tests.Services
{
    public class RouteServiceTests
    {
        [Fact]
        public void GetShortestRoute_ShouldReturnCorrectRoute()
        {
            Graph graph = new Graph();

            graph.AddUndirectedRoad(1, 2, 4);
            graph.AddUndirectedRoad(2, 3, 3);
            graph.AddUndirectedRoad(1, 3, 10);

            RouteService service = new RouteService(graph);

            var result = service.GetShortestRoute(1, 3);

            Assert.Equal(new List<int> { 1, 2, 3 }, result.Path);
            Assert.Equal(7, result.Distance);
        }

        [Fact]
        public void Constructor_ShouldRejectNullGraph()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new RouteService(null!));
        }
    }
}
