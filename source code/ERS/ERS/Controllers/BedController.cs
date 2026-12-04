
using ERS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERS.Controllers
{
    [ApiController]
    [Route("api/beds")]
    public class BedController : ControllerBase
    {
        private readonly HmersDbContext _context;

        public BedController(HmersDbContext context)
        {
            _context = context;
        }

        // GET: api/beds
        // Returns all beds with their ward and occupancy information.

        [HttpGet]
        public async Task<IActionResult> GetAllBeds()
        {
            var beds = await _context.Beds
                .AsNoTracking()
                .OrderBy(b => b.Bed_No)
                .Select(b => new
                {
                    bed_No = b.Bed_No,
                    ward_No = b.Ward_No,

                    ward_Name = _context.Wards
                        .Where(w => w.Ward_No == b.Ward_No)
                        .Select(w => w.Ward_Name)
                        .FirstOrDefault(),

                    isOccupied = _context.BedRecords
                        .Any(r => r.Bed_No == b.Bed_No
                            && r.Discharge_Date == null)
                })
                .ToListAsync();

            return Ok(beds);
        }

        // GET: api/beds/summary
        // Returns overall and ward-wise bed occupancy statistics.

        [HttpGet("summary")]
        public async Task<IActionResult> GetBedSummary()
        {
            var wards = await _context.Wards
                .AsNoTracking()
                .Select(w => new
                {
                    w.Ward_No,
                    w.Ward_Name
                })
                .ToListAsync();

            var beds = await _context.Beds
                .AsNoTracking()
                .Select(b => new
                {
                    b.Bed_No,
                    b.Ward_No
                })
                .ToListAsync();

            var activeAdmissions = await _context.BedRecords
                .AsNoTracking()
                .Where(r => r.Discharge_Date == null)
                .Select(r => r.Bed_No)
                .Distinct()
                .ToListAsync();

            var occupiedBedNumbers = activeAdmissions.ToHashSet();

            int totalBeds = beds.Count;

            int occupiedBeds = beds.Count(b =>
                occupiedBedNumbers.Contains(b.Bed_No));

            int availableBeds = totalBeds - occupiedBeds;

            double occupancyRate = totalBeds == 0
                ? 0
                : Math.Round(occupiedBeds * 100.0 / totalBeds, 2);

            var wardSummary = wards
                .Select(w =>
                {
                    var wardBeds = beds
                        .Where(b => b.Ward_No == w.Ward_No)
                        .ToList();

                    int wardTotal = wardBeds.Count;

                    int wardOccupied = wardBeds.Count(b =>
                        occupiedBedNumbers.Contains(b.Bed_No));

                    int wardAvailable = wardTotal - wardOccupied;

                    double wardOccupancyRate = wardTotal == 0
                        ? 0
                        : Math.Round(
                            wardOccupied * 100.0 / wardTotal, 2);

                    return new
                    {
                        ward_No = w.Ward_No,
                        ward_Name = w.Ward_Name,
                        totalBeds = wardTotal,
                        occupiedBeds = wardOccupied,
                        availableBeds = wardAvailable,
                        occupancyRate = wardOccupancyRate
                    };
                })
                .OrderBy(w => w.ward_No)
                .ToList();

            return Ok(new
            {
                totalBeds,
                occupiedBeds,
                availableBeds,
                occupancyRate,
                wards = wardSummary
            });
        }
    }
}
