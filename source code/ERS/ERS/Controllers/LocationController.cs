using ERS.Data;
using ERS.Models.Operations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERS.Controllers
{
    [ApiController]
    [Route("api/locations")]
    public class LocationController : ControllerBase
    {
        private readonly HmersDbContext _context;

        public LocationController(HmersDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Locations.AsNoTracking()
                .OrderBy(l => l.Location_Id).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var location = await _context.Locations.FindAsync(id);
            return location == null ? NotFound() : Ok(location);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Location location)
        {
            _context.Locations.Add(location);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById),
                new { id = location.Location_Id }, location);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Location updated)
        {
            var location = await _context.Locations.FindAsync(id);
            if (location == null) return NotFound();

            location.Location_Name = updated.Location_Name;
            location.Location_Type = updated.Location_Type;
            location.Latitude = updated.Latitude;
            location.Longitude = updated.Longitude;

            await _context.SaveChangesAsync();
            return Ok(location);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var location = await _context.Locations.FindAsync(id);
            if (location == null) return NotFound();

            _context.Locations.Remove(location);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}