using FloraManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FloraManager.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
            public DbSet<Plant> Plants { get; set; }
            public DbSet<PlantSpecies> PlantSpecies { get; set; }

            public DbSet<CareTask> CareTasks { get; set; }

            public DbSet<CareProduct> CareProducts { get; set; }

            public DbSet<ObservationNote> ObservationNotes { get; set; }

            public DbSet<TaskProduct> TaskProducts { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<TaskProduct>()
                .HasKey(tp => new { tp.CareTaskId, tp.CareProductId });

            builder.Entity<CareProduct>().Property(p => p.PricePerUnit).HasPrecision(18, 2);
            builder.Entity<TaskProduct>().Property(t => t.Cost).HasPrecision(18, 2);
            builder.Entity<TaskProduct>().Property(t => t.Quantity).HasPrecision(18, 2);

            
            builder.Entity<Plant>()
                .HasIndex(p => p.CommonName)
                .HasDatabaseName("IX_Plants_CommonName");

            builder.Entity<CareTask>()
                .HasIndex(t => t.ScheduledDate)
                .HasDatabaseName("IX_CareTasks_ScheduledDate");

            builder.Entity<CareTask>()
                .HasIndex(t => t.PlantId)
                .HasDatabaseName("IX_CareTasks_PlantId");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(w =>
                w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }
    }
}
