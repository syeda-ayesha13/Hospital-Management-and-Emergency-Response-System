
using ERS.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers
{
    [ApiController]
    [Route("api/routes")]
    public class RouteController : ControllerBase
    {
        private readonly RouteService _routeService;

        public RouteController(RouteService routeService)
        {
            _routeService = routeService;
        }

        [HttpGet("shortest")]
        public IActionResult GetShortestRoute(
            [FromQuery] int start,
            [FromQuery] int destination)
        {
            try
            {
                var result = _routeService.GetShortestRoute(
                    start,
                    destination
                );

                if (double.IsPositiveInfinity(result.Distance))
                {
                    return NotFound(new
                    {
                        message = "No route exists between these locations."
                    });
                }

                return Ok(new
                {
                    startLocation = start,
                    destinationLocation = destination,
                    path = result.Path,
                    totalDistance = result.Distance
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
