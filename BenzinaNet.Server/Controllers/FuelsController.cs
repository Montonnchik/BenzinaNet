using BenzinaNet.Server.Data;
using BenzinaNet.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace BenzinaNet.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Все методы контроллера требуют действующий JWT-токен
    public class FuelsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FuelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Получить все записи о топливе
        [HttpGet]
        [Authorize(Roles = "Driver,Employee,Admin")] // Просмотр доступен всем трём ролям
        public async Task<ActionResult<List<Fuel>>> GetFuels()
        {
            var fuels = await _context.Fuels.ToListAsync();
            return Ok(fuels);
        }

        // Получить топливо конкретной заправки
        [HttpGet("station/{gasStationId}")]
        [Authorize(Roles = "Driver,Employee,Admin")] // Все роли могут просматривать топливо
        public async Task<ActionResult<List<Fuel>>> GetFuelsByStation(int gasStationId)
        {
            var fuels = await _context.Fuels
                .Where(f => f.GasStationId == gasStationId)
                .ToListAsync();

            return Ok(fuels);
        }

        // Добавить запись о топливе
        [HttpPost]
        [Authorize(Roles = "Employee,Admin")] // Добавлять топливо могут сотрудники и администратор
        public async Task<ActionResult<Fuel>> CreateFuel(Fuel fuel)
        {
            var stationExists = await _context.GasStations
                .AnyAsync(s => s.Id == fuel.GasStationId);

            if (!stationExists)
            {
                return BadRequest("Заправка с таким ID не найдена.");
            }

            fuel.UpdatedAt = DateTime.UtcNow;

            _context.Fuels.Add(fuel);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetFuelsByStation),
                new { gasStationId = fuel.GasStationId },
                fuel
            );
        }

        // Обновить цену и количество топлива
        [HttpPut("{id}")]
        [Authorize(Roles = "Employee,Admin")] // Изменять топливо могут сотрудники и администратор
        public async Task<IActionResult> UpdateFuel(int id, Fuel updatedFuel)
        {
            var fuel = await _context.Fuels.FindAsync(id);

            if (fuel == null)
            {
                return NotFound();
            }

            fuel.Price = updatedFuel.Price;
            fuel.AvailableLiters = updatedFuel.AvailableLiters;
            fuel.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Удалять записи может только администратор
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteFuel(int id)
        {
            var fuel = await _context.Fuels.FindAsync(id);

            if (fuel == null)
            {
                return NotFound();
            }

            _context.Fuels.Remove(fuel);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    } 
} 