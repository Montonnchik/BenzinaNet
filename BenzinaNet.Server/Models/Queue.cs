
using System.ComponentModel.DataAnnotations;

namespace BenzinaNet.Server.Models {
    public class Queue {
        [Key]
        public int Id { get; set; }

        public int GasStationId { get; set; }

        public int CarsCount { get; set; }

        public int WaitingTimeMinutes { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public GasStation? GasStation { get; set; }
    }
}
