using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BenzinaNet.Server.Models {
    public class User {
        // Уникальный идентификатор пользователя
        [Key]
        public int Id { get; set; }

        // Имя пользователя для входа
        [Required]
        [MaxLength(50)]
        public string Login { get; set; } = string.Empty;

        // Хэш пароля (не сам пароль!)
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // Имя пользователя
        [MaxLength(100)]
        public string? FullName { get; set; }

        // Роль: Driver, Employee или Admin
        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = "Driver";

        // Идентификатор АЗС, к которой привязан сотрудник
        public int? GasStationId { get; set; }

        // Активен ли аккаунт
        public bool IsActive { get; set; } = true;
    }
}