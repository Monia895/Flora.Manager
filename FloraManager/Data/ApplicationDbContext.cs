using FloraManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FloraManager.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Plant> Plants { get; set; }

        public DbSet<CareTask> CareTasks { get; set; }

        public DbSet<CareProduct> CareProducts { get; set; }

        public DbSet<ObservationNote> ObservationNotes { get; set; }

        public DbSet<TaskProduct> TaskProducts { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<TaskProduct>()
                .HasKey(tp => new { tp.CareTaskId, tp.CareProductId });
        }

    }
}
