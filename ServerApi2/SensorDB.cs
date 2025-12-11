using Microsoft.EntityFrameworkCore;

namespace ServerApi2
{
    public class SensorDB : DbContext
    {
        public SensorDB(DbContextOptions<SensorDB> options) : base(options) { }

        public DbSet<SensorData> sensor_data => Set<SensorData>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseNpgsql(@"Host=localhost;Username=admin;Password=admin123;Database=sensor_data_db_net");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SensorData>().ToTable("sensor_data_table");
        }
    }
}
