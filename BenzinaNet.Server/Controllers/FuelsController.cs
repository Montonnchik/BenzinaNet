using BenzinaNet.Server.Data;
using BenzinaNet.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BenzinaNet.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FuelsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FuelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<bool> CanManageStation(int gasStationId)
        {
            if (User.IsInRole("Admin"))
                return true;

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                return false;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

            return user != null &&
                   user.IsActive &&
                   user.Role == "Employee" &&
                   user.GasStationId == gasStationId;
        }

        [HttpGet]
        [Authorize(Roles = "Driver,Employee,Admin")]
        public async Task<ActionResult<List<Fuel>>> GetFuels()
        {
            var fuels = await _context.Fuels.ToListAsync();
            return Ok(fuels);
        }

        [HttpGet("station/{gasStationId}")]
        [Authorize(Roles = "Driver,Employee,Admin")]
        public async Task<ActionResult<List<Fuel>>> GetFuelsByStation(int gasStationId)
        {
            var fuels = await _context.Fuels
                .Where(f => f.GasStationId == gasStationId)
                .ToListAsync();

            return Ok(fuels);
        }

        [HttpPost]
        [Authorize(Roles = "Employee,Admin")]
        public async Task<ActionResult<Fuel>> CreateFuel(Fuel fuel)
        {
            var stationExists = await _context.GasStations
                .AnyAsync(s => s.Id == fuel.GasStationId);

            if (!stationExists)
                return BadRequest("Заправка с таким ID не найдена.");

            if (!await CanManageStation(fuel.GasStationId))
                return Forbid();

            fuel.UpdatedAt = DateTime.UtcNow;
            _context.Fuels.Add(fuel);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetFuelsByStation),
                new { gasStationId = fuel.GasStationId },
                fuel);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Employee,Admin")]
        public async Task<IActionResult> UpdateFuel(int id, Fuel updatedFuel)
        {
            var fuel = await _context.Fuels.FindAsync(id);
            if (fuel == null)
                return NotFound();

            if (!await CanManageStation(fuel.GasStationId))
                return Forbid();

            fuel.Price = updatedFuel.Price;
            fuel.AvailableLiters = updatedFuel.AvailableLiters;
            fuel.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteFuel(int id)
        {
            var fuel = await _context.Fuels.FindAsync(id);
            if (fuel == null)
                return NotFound();

            _context.Fuels.Remove(fuel);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
