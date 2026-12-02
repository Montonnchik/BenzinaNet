
using System.ComponentModel.DataAnnotations;

namespace BenzinaNet.Server.Models {
    public class GasStation {
        // Уникальный идентификатор АЗС
        [Key]
        public int Id { get; set; }

        // Название заправки
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // Адрес заправки
        [Required]
        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;

        // Географическая широта
        public double Latitude { get; set; }

        // Географическая долгота
        public double Longitude { get; set; }

        // Работает ли заправка
        public bool IsActive { get; set; } = true;
    }
}
