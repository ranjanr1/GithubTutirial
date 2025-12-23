using USATravelTracker.Models;

namespace USATravelTracker.Services
{
    public interface ITravelService
    {
        Task<IEnumerable<TravelEntry>> GetAllEntriesAsync();
        Task<TravelEntry?> GetEntryByIdAsync(int id);
        Task<TravelEntry> AddEntryAsync(TravelEntry entry);
        Task<TravelEntry> UpdateEntryAsync(TravelEntry entry);
        Task<bool> DeleteEntryAsync(int id);
        Task<TravelSummary> GetTravelSummaryAsync();
        Task<IEnumerable<TravelEntry>> GetEntriesByYearAsync(int year);
        Task<IEnumerable<TravelEntry>> GetEntriesByDateRangeAsync(DateTime startDate, DateTime endDate);
        int CalculateDaysInUSA(DateTime entryDate, DateTime exitDate);
    }
}
