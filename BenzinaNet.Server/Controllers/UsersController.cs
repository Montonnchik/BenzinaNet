
using BenzinaNet.Server.Data;
using BenzinaNet.Server.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;

namespace BenzinaNet.Server.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public UsersController(ApplicationDbContext context) {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        // Получить всех пользователей
        [HttpGet]
        public async Task<ActionResult<List<UserResponse>>> GetUsers() {
            var users = await _context.Users
                .Select(u => new UserResponse
                {
                    Id = u.Id,
                    Login = u.Login,
                    FullName = u.FullName,
                    Role = u.Role,
                    GasStationId = u.GasStationId,
                    IsActive = u.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        // Получить пользователя по ID
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponse>> GetUser(int id) {
            var user = await _context.Users.FindAsync(id);

            if (user == null) {
                return NotFound();
            }

            return Ok(ToResponse(user));
        }

        // Создать пользователя
        [HttpPost]
        public async Task<ActionResult<UserResponse>> CreateUser(
            UserCreateRequest request) {
            if (await _context.Users.AnyAsync(u => u.Login == request.Login)) {
                return BadRequest("Пользователь с таким логином уже существует.");
            }

            if (!IsValidRole(request.Role)) {
                return BadRequest("Указана неизвестная роль пользователя.");
            }

            if (request.Role == "Employee") {
                if (request.GasStationId == null) {
                    return BadRequest("Для сотрудника необходимо указать заправку.");
                }

                bool stationExists = await _context.GasStations
                    .AnyAsync(s => s.Id == request.GasStationId);

                if (!stationExists) {
                    return BadRequest("Указанная заправка не найдена.");
                }
            }

            var user = new User
            {
                Login = request.Login,
                FullName = request.FullName,
                Role = request.Role,
                GasStationId = request.Role == "Employee"
                    ? request.GasStationId
                    : null,
                IsActive = true
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.Password
            );

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetUser),
                new { id = user.Id },
                ToResponse(user)
            );
        }

        // Изменить данные пользователя
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(
            int id,
            UserUpdateRequest request) {
            var user = await _context.Users.FindAsync(id);

            if (user == null) {
                return NotFound();
            }

            if (!IsValidRole(request.Role)) {
                return BadRequest("Указана неизвестная роль пользователя.");
            }

            if (request.Role == "Employee") {
                if (request.GasStationId == null) {
                    return BadRequest("Для сотрудника необходимо указать заправку.");
                }

                bool stationExists = await _context.GasStations
                    .AnyAsync(s => s.Id == request.GasStationId);

                if (!stationExists) {
                    return BadRequest("Указанная заправка не найдена.");
                }
            }

            user.FullName = request.FullName;
            user.Role = request.Role;
            user.GasStationId = request.Role == "Employee"
                ? request.GasStationId
                : null;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Заблокировать или разблокировать пользователя
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateUserStatus(
            int id,
            UserStatusRequest request) {
            var user = await _context.Users.FindAsync(id);

            if (user == null) {
                return NotFound();
            }

            user.IsActive = request.IsActive;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Проверить допустимость роли
        private static bool IsValidRole(string role) {
            return role == "Driver"
                || role == "Employee"
                || role == "Admin";
        }

        // Подготовить безопасный ответ без пароля
        private static UserResponse ToResponse(User user) {
            return new UserResponse
            {
                Id = user.Id,
                Login = user.Login,
                FullName = user.FullName,
                Role = user.Role,
                GasStationId = user.GasStationId,
                IsActive = user.IsActive
            };
        }
    }

    // Данные для создания пользователя
    public class UserCreateRequest {
        [Required]
        [MaxLength(50)]
        public string Login { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? FullName { get; set; }

        [Required]
        public string Role { get; set; } = "Driver";

        public int? GasStationId { get; set; }
    }

    // Данные для редактирования пользователя
    public class UserUpdateRequest {
        [MaxLength(100)]
        public string? FullName { get; set; }

        [Required]
        public string Role { get; set; } = "Driver";

        public int? GasStationId { get; set; }
    }

    // Данные для блокировки и разблокировки
    public class UserStatusRequest {
        public bool IsActive { get; set; }
    }

    // Информация о пользователе, возвращаемая API
    public class UserResponse {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string Role { get; set; } = string.Empty;
        public int? GasStationId { get; set; }
        public bool IsActive { get; set; }
    }
}
