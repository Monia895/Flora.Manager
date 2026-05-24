using FloraManager.Models;

namespace FloraManager.Services
{
    public interface IPlantService
    {
        Task<IEnumerable<Plant>> GetAllActivePlantsAsync();
        Task<Plant?> GetPlantByIdAsync(int id);
        Task AddPlantAsync(Plant plant);
        Task UpdatePlantAsync(Plant plant);
        Task DeletePlantAsync(int id);
    }
}