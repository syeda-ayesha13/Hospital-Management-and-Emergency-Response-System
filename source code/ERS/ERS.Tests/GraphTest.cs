
using ERS.Core.DataStructures;
using Xunit;

namespace ERS.Tests.DataStructures
{
    public class GraphTests
    {
        [Fact]
        public void AddLocation_ShouldCreateLocation()
        {
            Graph graph = new Graph();

            graph.AddLocation(1);

            Assert.True(graph.ContainsLocation(1));
        }

        [Fact]
        public void AddUndirectedRoad_ShouldConnectBothLocations()
        {
            Graph graph = new Graph();

            graph.AddUndirectedRoad(1, 2, 5);

            Assert.Single(graph.GetNeighbors(1));
            Assert.Single(graph.GetNeighbors(2));

            Assert.Equal(2, graph.GetNeighbors(1)[0].Destination);
            Assert.Equal(1, graph.GetNeighbors(2)[0].Destination);
        }

        [Fact]
        public void AddDirectedRoad_ShouldConnectOnlyOneDirection()
        {
            Graph graph = new Graph();

            graph.AddDirectedRoad(1, 2, 5);

            Assert.Single(graph.GetNeighbors(1));
            Assert.Empty(graph.GetNeighbors(2));
        }
    }
}
