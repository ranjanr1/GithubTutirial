using Microsoft.EntityFrameworkCore;
using USATravelTracker.Data;
using USATravelTracker.Models;

namespace USATravelTracker.Services
{
    public class TravelService : ITravelService
    {
        private readonly TravelDbContext _context;

        public TravelService(TravelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TravelEntry>> GetAllEntriesAsync()
        {
            return await _context.TravelEntries
                .OrderByDescending(e => e.EntryDate)
                .ToListAsync();
        }

        public async Task<TravelEntry?> GetEntryByIdAsync(int id)
        {
            return await _context.TravelEntries.FindAsync(id);
        }

        public async Task<TravelEntry> AddEntryAsync(TravelEntry entry)
        {
            // Calculate days in USA
            entry.DaysInsideUSA = CalculateDaysInUSA(entry.EntryDate, entry.ExitDate);
            entry.CreatedDate = DateTime.UtcNow;
            
            _context.TravelEntries.Add(entry);
            await _context.SaveChangesAsync();
            return entry;
        }

        public async Task<TravelEntry> UpdateEntryAsync(TravelEntry entry)
        {
            // Recalculate days in USA
            entry.DaysInsideUSA = CalculateDaysInUSA(entry.EntryDate, entry.ExitDate);
            entry.ModifiedDate = DateTime.UtcNow;
            
            _context.Entry(entry).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entry;
        }

        public async Task<bool> DeleteEntryAsync(int id)
        {
            var entry = await _context.TravelEntries.FindAsync(id);
            if (entry == null)
                return false;

            _context.TravelEntries.Remove(entry);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<TravelSummary> GetTravelSummaryAsync()
        {
            var entries = await _context.TravelEntries.ToListAsync();
            
            var summary = new TravelSummary
            {
                TotalTrips = entries.Count,
                TotalDaysInUSA = entries.Sum(e => e.DaysInsideUSA),
                FirstEntryDate = entries.Any() ? entries.Min(e => e.EntryDate) : null,
                LastExitDate = entries.Any() ? entries.Max(e => e.ExitDate) : null,
                DaysByYear = entries
                    .GroupBy(e => e.EntryDate.Year)
                    .ToDictionary(g => g.Key, g => g.Sum(e => e.DaysInsideUSA)),
                DaysByVisaType = entries
                    .GroupBy(e => e.VisaType)
                    .ToDictionary(g => g.Key, g => g.Sum(e => e.DaysInsideUSA))
            };

            return summary;
        }

        public async Task<IEnumerable<TravelEntry>> GetEntriesByYearAsync(int year)
        {
            return await _context.TravelEntries
                .Where(e => e.EntryDate.Year == year || e.ExitDate.Year == year)
                .OrderBy(e => e.EntryDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<TravelEntry>> GetEntriesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.TravelEntries
                .Where(e => e.EntryDate >= startDate && e.ExitDate <= endDate)
                .OrderBy(e => e.EntryDate)
                .ToListAsync();
        }

        public int CalculateDaysInUSA(DateTime entryDate, DateTime exitDate)
        {
            if (exitDate < entryDate)
                return 0;

            // Calculate the number of days including both entry and exit dates
            var days = (exitDate - entryDate).Days + 1;
            return days;
        }
    }
}
