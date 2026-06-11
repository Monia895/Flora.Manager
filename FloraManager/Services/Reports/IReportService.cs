namespace FloraManager.Services
{
    public interface IReportService
    {
        Task<byte[]> GeneratePlantCardAsync(int plantId);
        Task<byte[]> GenerateCareScheduleAsync(int plantId);
        Task<byte[]> GenerateCareHistoryAsync(int plantId);
    }
}
