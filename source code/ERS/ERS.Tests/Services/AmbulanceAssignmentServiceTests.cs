
using ERS.Core.DataStructures;
using ERS.Core.Models;
using ERS.Core.Services;
using Xunit;

namespace ERS.Tests.Services
{
    public class AmbulanceAssignmentServiceTests
    {
        [Fact]
        public void FindNearestAmbulance_ShouldSelectNearest()
        {
            Graph graph = new Graph();

            graph.AddUndirectedRoad(1, 2, 5);
            graph.AddUndirectedRoad(2, 3, 3);
            graph.AddUndirectedRoad(4, 3, 2);

            RouteService routeService = new RouteService(graph);
            AmbulanceAssignmentService service =
                new AmbulanceAssignmentService(routeService);

            var ambulances = new List<AmbulanceCandidate>
            {
                new AmbulanceCandidate(101, 1, true),
                new AmbulanceCandidate(102, 4, true)
            };

            var result = service.FindNearestAmbulance(ambulances, 3);

            Assert.Equal(102, result.Ambulance!.AmbulanceId);
            Assert.Equal(2, result.Distance);
            Assert.Equal(new List<int> { 4, 3 }, result.Path);
        }

        [Fact]
        public void FindNearestAmbulance_ShouldIgnoreUnavailableAmbulances()
        {
            Graph graph = new Graph();
            graph.AddUndirectedRoad(1, 2, 5);
            graph.AddUndirectedRoad(3, 2, 2);

            RouteService routeService = new RouteService(graph);
            AmbulanceAssignmentService service =
                new AmbulanceAssignmentService(routeService);

            var ambulances = new List<AmbulanceCandidate>
            {
                new AmbulanceCandidate(101, 1, false),
                new AmbulanceCandidate(102, 3, true)
            };

            var result = service.FindNearestAmbulance(ambulances, 2);

            Assert.Equal(102, result.Ambulance!.AmbulanceId);
        }

        [Fact]
        public void FindNearestAmbulance_ShouldIgnoreUnreachableAmbulances()
        {
            Graph graph = new Graph();

            graph.AddUndirectedRoad(1, 2, 5);
            graph.AddLocation(3);
            graph.AddLocation(4);

            RouteService routeService = new RouteService(graph);
            AmbulanceAssignmentService service =
                new AmbulanceAssignmentService(routeService);

            var ambulances = new List<AmbulanceCandidate>
            {
                new AmbulanceCandidate(101, 3, true),
                new AmbulanceCandidate(102, 1, true)
            };

            var result = service.FindNearestAmbulance(ambulances, 2);

            Assert.Equal(102, result.Ambulance!.AmbulanceId);
            Assert.Equal(5, result.Distance);
        }

        [Fact]
        public void FindNearestAmbulance_ShouldReturnNull_WhenNoneAvailable()
        {
            Graph graph = new Graph();
            graph.AddLocation(1);

            RouteService routeService = new RouteService(graph);
            AmbulanceAssignmentService service =
                new AmbulanceAssignmentService(routeService);

            var ambulances = new List<AmbulanceCandidate>
            {
                new AmbulanceCandidate(101, 1, false)
            };

            var result = service.FindNearestAmbulance(ambulances, 1);

            Assert.Null(result.Ambulance);
            Assert.Empty(result.Path);
            Assert.Equal(double.PositiveInfinity, result.Distance);
        }
    }
}
