
using System.ComponentModel.DataAnnotations;

namespace BenzinaNet.Server.Models {
    public class Fuel {
        [Key]
        public int Id { get; set; }

        public int GasStationId { get; set; }

        [Required]
        [MaxLength(10)]
        public string FuelType { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public decimal AvailableLiters { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public GasStation? GasStation { get; set; }
    }
}
