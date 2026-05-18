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

    }
}
