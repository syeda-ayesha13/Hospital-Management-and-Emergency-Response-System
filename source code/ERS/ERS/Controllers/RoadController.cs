using ERS.Data;
using ERS.Models.Operations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERS.Controllers
{
    [ApiController]
    [Route("api/roads")]
    public class RoadController : ControllerBase
    {
        private readonly HmersDbContext _context;

        public RoadController(HmersDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roads = await _context.Roads.AsNoTracking()
                .OrderBy(r => r.Road_Id)
                .Select(r => new
                {
                    r.Road_Id,
                    r.From_Location_Id,
                    fromLocation = _context.Locations
                        .Where(l => l.Location_Id == r.From_Location_Id)
                        .Select(l => l.Location_Name).FirstOrDefault(),
                    r.To_Location_Id,
                    toLocation = _context.Locations
                        .Where(l => l.Location_Id == r.To_Location_Id)
                        .Select(l => l.Location_Name).FirstOrDefault(),
                    r.Distance_Km,
                    r.Travel_Time_Min,
                    r.Road_Type
                }).ToListAsync();

            return Ok(roads);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var road = await _context.Roads.FindAsync(id);
            return road == null ? NotFound() : Ok(road);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Road road)
        {
            _context.Roads.Add(road);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById),
                new { id = road.Road_Id }, road);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Road updated)
        {
            var road = await _context.Roads.FindAsync(id);
            if (road == null) return NotFound();

            road.From_Location_Id = updated.From_Location_Id;
            road.To_Location_Id = updated.To_Location_Id;
            road.Distance_Km = updated.Distance_Km;
            road.Travel_Time_Min = updated.Travel_Time_Min;
            road.Road_Type = updated.Road_Type;

            await _context.SaveChangesAsync();
            return Ok(road);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var road = await _context.Roads.FindAsync(id);
            if (road == null) return NotFound();

            _context.Roads.Remove(road);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}