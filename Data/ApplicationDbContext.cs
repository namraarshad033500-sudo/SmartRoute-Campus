using Microsoft.EntityFrameworkCore;
using SmartRouteCampus.Models;

namespace SmartRouteCampus.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Bus> Buses { get; set; }

        public DbSet<BusDriver> BusDrivers { get; set; }

        public DbSet<BusRoute> BusRoutes { get; set; }

        public DbSet<BusRoute> Routes { get; set; }

        public DbSet<BusDriver> Drivers { get; set; }

        public DbSet<BusAlert> BusAlerts { get; set; }

        public DbSet<LocationLog> LocationLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Bus>()
                .HasOne(b => b.AssignedRoute)
                .WithMany(r => r.Buses)
                .HasForeignKey(b => b.RouteId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}