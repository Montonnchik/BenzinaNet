
using BenzinaNet.Server.Data;
using BenzinaNet.Server.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace BenzinaNet.Server.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase {
        // Подключение к базе данных
        private readonly ApplicationDbContext _context;

        // Инструмент для проверки паролей пользователей
        private readonly PasswordHasher<User> _passwordHasher;

        // Доступ к настройкам приложения, включая настройки JWT
        private readonly IConfiguration _configuration;

        // Создаём контроллер и получаем необходимые ему зависимости
        public AuthController(
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            // Сохраняем подключение к базе данных
            _context = context;

            // Сохраняем доступ к настройкам приложения
            _configuration = configuration;

            // Создаём инструмент для проверки паролей
            _passwordHasher = new PasswordHasher<User>();
        }

        // Вход в систему
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request) {
            // Ищем пользователя по логину
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Login == request.Login);

            if (user == null) {
                return Unauthorized("Неверный логин или пароль.");
            }

            // Проверяем, не заблокирован ли аккаунт
            if (!user.IsActive) {
                return Unauthorized("Ваш аккаунт заблокирован.");
            }

            // Проверяем пароль
            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password
            );

            if (result == PasswordVerificationResult.Failed) {
                return Unauthorized("Неверный логин или пароль.");
            }

            // Формируем данные пользователя, которые будут записаны в токен
            var claims = new[]
            {
    // Уникальный идентификатор пользователя
    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),

    // Логин пользователя
    new Claim(ClaimTypes.Name, user.Login),

    // Роль пользователя (Driver, Employee или Admin)
    new Claim(ClaimTypes.Role, user.Role)
};

            // Получаем настройки JWT из конфигурации
            var jwtSettings = _configuration.GetSection("Jwt");

            // Получаем секретный ключ для подписи токена
            var key = jwtSettings["Key"]
                ?? throw new InvalidOperationException("JWT key is missing.");

            // Создаём ключ для цифровой подписи
            var signingKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));

            // Выбираем алгоритм цифровой подписи
            var credentials = new SigningCredentials(
                signingKey,
                SecurityAlgorithms.HmacSha256);

            // Создаём JWT-токен с данными пользователя
            var token = new JwtSecurityToken(
                // Кто создал токен
                issuer: jwtSettings["Issuer"],

                // Для кого предназначен токен
                audience: jwtSettings["Audience"],

                // Какие данные пользователя будут внутри токена
                claims: claims,

                // Время окончания действия токена — через 2 часа
                expires: DateTime.UtcNow.AddHours(2),

                // Данные для цифровой подписи
                signingCredentials: credentials);

            // Преобразуем токен в строку для отправки клиенту
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            // Возвращаем клиенту токен и основные сведения о пользователе
            return Ok(new
            {
                message = "Вход выполнен успешно.",
                token = tokenString,
                expiresAt = token.ValidTo,
                id = user.Id,
                login = user.Login,
                fullName = user.FullName,
                role = user.Role,
                gasStationId = user.GasStationId
            });
        }
    }

    // Данные, которые пользователь отправляет при входе
    public class LoginRequest {
        public string Login { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
