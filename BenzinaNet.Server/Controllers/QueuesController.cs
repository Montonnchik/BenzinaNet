
using BenzinaNet.Server.Data;
using BenzinaNet.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BenzinaNet.Server.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class QueuesController : ControllerBase {
        private readonly ApplicationDbContext _context;

        public QueuesController(ApplicationDbContext context) {
            _context = context;
        }

        // Получить все данные об очередях
        [HttpGet]
        public async Task<ActionResult<List<Queue>>> GetQueues() {
            var queues = await _context.Queues.ToListAsync();

            return Ok(queues);
        }

        // Получить очередь конкретной заправки
        [HttpGet("station/{gasStationId}")]
        public async Task<ActionResult<Queue>> GetQueueByStation(int gasStationId) {
            var queue = await _context.Queues
                .FirstOrDefaultAsync(q => q.GasStationId == gasStationId);

            if (queue == null) {
                return NotFound();
            }

            return Ok(queue);
        }

        // Добавить информацию об очереди
        [HttpPost]
        public async Task<ActionResult<Queue>> CreateQueue(Queue queue) {
            var stationExists = await _context.GasStations
                .AnyAsync(s => s.Id == queue.GasStationId);

            if (!stationExists) {
                return BadRequest("Заправка с таким ID не найдена.");
            }

            queue.UpdatedAt = DateTime.UtcNow;

            _context.Queues.Add(queue);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetQueueByStation),
                new { gasStationId = queue.GasStationId },
                queue
            );
        }

        // Обновить информацию об очереди
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQueue(int id, Queue updatedQueue) {
            var queue = await _context.Queues.FindAsync(id);

            if (queue == null) {
                return NotFound();
            }

            queue.CarsCount = updatedQueue.CarsCount;
            queue.WaitingTimeMinutes = updatedQueue.WaitingTimeMinutes;
            queue.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Удалить запись об очереди
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQueue(int id) {
            var queue = await _context.Queues.FindAsync(id);

            if (queue == null) {
                return NotFound();
            }

            _context.Queues.Remove(queue);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
