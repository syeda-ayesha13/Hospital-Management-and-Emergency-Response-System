using ERS.Data;
using ERS.Models.Operations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERS.Controllers
{
    [ApiController]
    [Route("api/rooms")]
    public class RoomController : ControllerBase
    {
        private readonly HmersDbContext _context;

        public RoomController(HmersDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rooms = await _context.Rooms.AsNoTracking()
                .OrderBy(r => r.Room_No)
                .Select(r => new
                {
                    r.Room_No,
                    r.Dept_Id,
                    r.Room_Type,
                    IsOccupied = _context.RoomRecords.Any(rr =>
                        rr.Room_No == r.Room_No && rr.Discharge_Date == null)
                }).ToListAsync();

            return Ok(rooms);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var rooms = await _context.Rooms.AsNoTracking().ToListAsync();
            var activeRooms = await _context.RoomRecords.AsNoTracking()
                .Where(r => r.Discharge_Date == null)
                .Select(r => r.Room_No).Distinct().ToListAsync();

            int occupied = rooms.Count(r => activeRooms.Contains(r.Room_No));

            return Ok(new
            {
                totalRooms = rooms.Count,
                occupiedRooms = occupied,
                availableRooms = rooms.Count - occupied,
                occupancyRate = rooms.Count == 0 ? 0 :
                    Math.Round(occupied * 100.0 / rooms.Count, 2)
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            return room == null ? NotFound() : Ok(room);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Room room)
        {
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = room.Room_No }, room);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Room updated)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return NotFound();

            room.Dept_Id = updated.Dept_Id;
            room.Room_Type = updated.Room_Type;

            await _context.SaveChangesAsync();
            return Ok(room);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return NotFound();

            if (await _context.RoomRecords.AnyAsync(r => r.Room_No == id))
                return Conflict("Room has admission records and cannot be deleted.");

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}