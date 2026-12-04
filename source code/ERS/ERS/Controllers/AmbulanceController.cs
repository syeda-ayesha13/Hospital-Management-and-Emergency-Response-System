using ERS.Data;
using ERS.Models.Operations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERS.Controllers
{
    [ApiController]
    [Route("api/ambulances")]
    public class AmbulanceController : ControllerBase
    {
        private readonly HmersDbContext _context;

        public AmbulanceController(HmersDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Ambulances.AsNoTracking()
                .OrderBy(a => a.Unit_Id).ToListAsync());
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var ambulances = await _context.Ambulances.AsNoTracking().ToListAsync();

            return Ok(new
            {
                total = ambulances.Count,
                available = ambulances.Count(a => a.Status.ToLower() == "available"),
                busy = ambulances.Count(a => a.Status.ToLower() == "busy"),
                maintenance = ambulances.Count(a => a.Status.ToLower() == "maintenance"),
                ambulances
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ambulance = await _context.Ambulances.FindAsync(id);
            return ambulance == null ? NotFound() : Ok(ambulance);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Ambulance ambulance)
        {
            _context.Ambulances.Add(ambulance);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = ambulance.Unit_Id }, ambulance);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Ambulance updated)
        {
            var ambulance = await _context.Ambulances.FindAsync(id);
            if (ambulance == null) return NotFound();

            ambulance.Unit_Code = updated.Unit_Code;
            ambulance.Unit_Type = updated.Unit_Type;
            ambulance.Dept_Id = updated.Dept_Id;
            ambulance.Base_Location_Id = updated.Base_Location_Id;
            ambulance.Status = updated.Status;

            await _context.SaveChangesAsync();
            return Ok(ambulance);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ambulance = await _context.Ambulances.FindAsync(id);
            if (ambulance == null) return NotFound();

            _context.Ambulances.Remove(ambulance);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}