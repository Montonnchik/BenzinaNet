
using BenzinaNet.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace BenzinaNet.Server.Data {
    public class ApplicationDbContext : DbContext {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options) {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<GasStation> GasStations { get; set; }
        public DbSet<Fuel> Fuels { get; set; }
        public DbSet<Queue> Queues { get; set; }
    }
}
