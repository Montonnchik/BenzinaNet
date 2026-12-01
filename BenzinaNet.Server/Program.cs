using BenzinaNet.Server.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
var builder = WebApplication.CreateBuilder(args);
// Получаем настройки JWT из конфигурации приложения
var jwtSettings = builder.Configuration.GetSection("Jwt");

// Получаем секретный ключ для проверки подписи токенов
// Если ключ не найден, сервер не должен запускаться
var jwtKey = jwtSettings["Key"]
    ?? throw new InvalidOperationException("JWT key is missing.");

// Настраиваем проверку JWT-токенов при запросах к серверу
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Указываем правила проверки токена
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Проверяем, кем был создан токен
            ValidateIssuer = true,
            ValidIssuer = jwtSettings["Issuer"],

            // Проверяем, для кого предназначен токен
            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],

            // Проверяем подлинность цифровой подписи токена
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            // Проверяем, не истёк ли срок действия токена
            ValidateLifetime = true,

            ClockSkew = TimeSpan.FromSeconds(30)
        };

        // Временно проверяем, приходит ли токен от Postman
        options.Events = new JwtBearerEvents
        {
            // Выводим метод и путь запроса, а также наличие заголовка
            OnMessageReceived = context =>
            {
                Console.WriteLine(
                    $"Запрос: {context.Request.Method} {context.Request.Path}");

                Console.WriteLine(
                    $"Authorization получен: " +
                    $"{context.Request.Headers.ContainsKey("Authorization")}");

                return Task.CompletedTask;
            },

            // Выводим причину ошибки проверки токена
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine(
                    $"Ошибка проверки JWT: {context.Exception.Message}");

                return Task.CompletedTask;
            },

            // Выводим информацию об отказе в авторизации
            OnChallenge = context =>
            {
                Console.WriteLine(
                    $"JWT Challenge: {context.Error} — {context.ErrorDescription}");

                return Task.CompletedTask;
            }
        };
    });

// Подключаем систему проверки прав доступа пользователей
builder.Services.AddAuthorization();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
}

// Включаем перенаправление HTTP-запросов на HTTPS
app.UseHttpsRedirection();

// Проверяем наличие и подлинность JWT-токена пользователя
app.UseAuthentication();

// Проверяем, разрешено ли пользователю выполнять запрошенное действие
app.UseAuthorization();

app.MapControllers();

app.Run();
