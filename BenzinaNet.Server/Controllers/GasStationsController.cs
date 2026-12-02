
using BenzinaNet.Server.Data;
using BenzinaNet.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace BenzinaNet.Server.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class GasStationsController : ControllerBase {
        private readonly ApplicationDbContext _context;

        public GasStationsController(ApplicationDbContext context) {
            _context = context;
        }

        // Получить список активных заправок могут авторизованные пользователи
        [Authorize(Roles = "Driver,Employee,Admin")]
        [HttpGet]
        public async Task<ActionResult<List<GasStation>>> GetGasStations()
        {
            var stations = await _context.GasStations
                .Where(station => station.IsActive)
                .ToListAsync();

            return Ok(stations);
        }

        // Полный список АЗС, включая неактивные, доступен только администратору.
        [Authorize(Roles = "Admin")]
        [HttpGet("admin/all")]
        public async Task<ActionResult<List<GasStation>>> GetAllGasStationsForAdmin()
        {
            var stations = await _context.GasStations
                .OrderBy(station => station.Id)
                .ToListAsync();

            return Ok(stations);
        }

        // Получить информацию об одной заправке могут авторизованные пользователи
        [Authorize(Roles = "Driver,Employee,Admin")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GasStation>> GetGasStation(int id)
        {
            var station = await _context.GasStations
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);

            if (station == null) {
                return NotFound();
            }

            return Ok(station);
        }

        // Создавать новые заправки может только администратор
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<GasStation>> CreateGasStation(GasStation station)
        {
            _context.GasStations.Add(station);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetGasStation),
                new { id = station.Id },
                station
            );
        }

        // Изменять информацию о заправках может только администратор
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGasStation(int id, GasStation updatedStation)
        {
            var station = await _context.GasStations.FindAsync(id);

            if (station == null) {
                return NotFound();
            }

            station.Name = updatedStation.Name;
            station.Address = updatedStation.Address;
            station.Latitude = updatedStation.Latitude;
            station.Longitude = updatedStation.Longitude;
            station.IsActive = updatedStation.IsActive;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
