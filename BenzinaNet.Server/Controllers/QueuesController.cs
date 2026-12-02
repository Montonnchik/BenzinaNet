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
    public class QueuesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public QueuesController(ApplicationDbContext context)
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
        public async Task<ActionResult<List<Queue>>> GetQueues()
        {
            var queues = await _context.Queues.ToListAsync();
            return Ok(queues);
        }

        [HttpGet("station/{gasStationId}")]
        [Authorize(Roles = "Driver,Employee,Admin")]
        public async Task<ActionResult<Queue>> GetQueueByStation(int gasStationId)
        {
            var queue = await _context.Queues
                .FirstOrDefaultAsync(q => q.GasStationId == gasStationId);

            if (queue == null)
                return NotFound();

            return Ok(queue);
        }

        [HttpPost]
        [Authorize(Roles = "Employee,Admin")]
        public async Task<ActionResult<Queue>> CreateQueue(Queue queue)
        {
            var stationExists = await _context.GasStations
                .AnyAsync(s => s.Id == queue.GasStationId);

            if (!stationExists)
                return BadRequest("Заправка с таким ID не найдена.");

            if (!await CanManageStation(queue.GasStationId))
                return Forbid();

            queue.UpdatedAt = DateTime.UtcNow;
            _context.Queues.Add(queue);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetQueueByStation),
                new { gasStationId = queue.GasStationId },
                queue);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Employee,Admin")]
        public async Task<IActionResult> UpdateQueue(int id, Queue updatedQueue)
        {
            var queue = await _context.Queues.FindAsync(id);
            if (queue == null)
                return NotFound();

            if (!await CanManageStation(queue.GasStationId))
                return Forbid();

            queue.CarsCount = updatedQueue.CarsCount;
            queue.WaitingTimeMinutes = updatedQueue.WaitingTimeMinutes;
            queue.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteQueue(int id)
        {
            var queue = await _context.Queues.FindAsync(id);
            if (queue == null)
                return NotFound();

            _context.Queues.Remove(queue);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
