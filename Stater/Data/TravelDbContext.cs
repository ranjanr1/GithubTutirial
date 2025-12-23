using Microsoft.EntityFrameworkCore;
using USATravelTracker.Models;

namespace USATravelTracker.Data
{
    public class TravelDbContext : DbContext
    {
        public TravelDbContext(DbContextOptions<TravelDbContext> options)
            : base(options)
        {
        }

        public DbSet<TravelEntry> TravelEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TravelEntry>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.VisaType).IsRequired();
                entity.Property(e => e.EntryDate).IsRequired();
                entity.Property(e => e.ExitDate).IsRequired();
                entity.HasIndex(e => e.EntryDate);
                entity.HasIndex(e => e.ExitDate);
            });
        }
    }
}
