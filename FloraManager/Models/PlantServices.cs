using FloraManager.Data;
using FloraManager.Models;
using Microsoft.EntityFrameworkCore;

namespace FloraManager.Services
{
    public class PlantService : IPlantService
    {
        private readonly ApplicationDbContext _context;
        public PlantService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plant>> GetAllActivePlantsAsync()
        {
            return await _context.Plants
                .Include(p => p.PlantSpecies)
                .Where(p => p.IsActive)
                .ToListAsync();
        }

        public async Task<Plant?> GetPlantByIdAsync(int id)
        {
            return await _context.Plants
                .Include(p => p.PlantSpecies)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        }

        public async Task AddPlantAsync(Plant plant)
        {
            plant.AddedDate = DateTime.UtcNow;
            plant.IsActive = true;
            plant.PlantSpecies = null;

            if (string.IsNullOrEmpty(plant.HealthStatus))
            {
                plant.HealthStatus = "Dobry";
            }

            _context.Plants.Add(plant);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePlantAsync(Plant plant)
        {
            plant.PlantSpecies = null;

            if (plant.PlantSpeciesId == 0)
            {
                plant.PlantSpeciesId = await _context.Plants
                    .Where(p => p.Id == plant.Id)
                    .Select(p => p.PlantSpeciesId)
                    .FirstOrDefaultAsync();
            }

            _context.Plants.Update(plant);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePlantAsync(int id)
        {
            var plant = await _context.Plants.FindAsync(id);
            if (plant != null)
            {
                plant.IsActive = false;
                await _context.SaveChangesAsync();
            }
        }
    }
}