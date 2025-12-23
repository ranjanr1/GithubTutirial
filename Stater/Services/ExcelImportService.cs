using OfficeOpenXml;
using USATravelTracker.Models;

namespace USATravelTracker.Services
{
    public interface IExcelImportService
    {
        Task<List<TravelEntry>> ImportFromExcelAsync(Stream fileStream);
    }

    public class ExcelImportService : IExcelImportService
    {
        private readonly ITravelService _travelService;

        public ExcelImportService(ITravelService travelService)
        {
            _travelService = travelService;
        }

        public Task<List<TravelEntry>> ImportFromExcelAsync(Stream fileStream)
        {
            var entries = new List<TravelEntry>();

            using (var package = new ExcelPackage(fileStream))
            {
                var worksheet = package.Workbook.Worksheets[0];
                var rowCount = worksheet.Dimension?.Rows ?? 0;

                // Start from row 3 (assuming headers are in row 3 based on the Excel structure)
                for (int row = 4; row <= rowCount; row++)
                {
                    // Skip empty rows
                    var entryDateValue = worksheet.Cells[row, 3].Value;
                    if (entryDateValue == null)
                        continue;

                    try
                    {
                        var entry = new TravelEntry();

                        // Column 1: No
                        if (int.TryParse(worksheet.Cells[row, 1].Value?.ToString(), out int no))
                            entry.No = no;

                        // Column 2: Visa Type
                        entry.VisaType = worksheet.Cells[row, 2].Value?.ToString() ?? string.Empty;

                        // Column 3: Entry Date
                        if (DateTime.TryParse(worksheet.Cells[row, 3].Value?.ToString(), out DateTime entryDate))
                            entry.EntryDate = entryDate;
                        else
                            continue; // Skip if entry date is invalid

                        // Column 4: Exit Date
                        if (DateTime.TryParse(worksheet.Cells[row, 4].Value?.ToString(), out DateTime exitDate))
                            entry.ExitDate = exitDate;
                        else
                            continue; // Skip if exit date is invalid

                        // Column 5: Passport
                        entry.PassportNumber = worksheet.Cells[row, 5].Value?.ToString();

                        // Column 6: I797
                        entry.I797Number = worksheet.Cells[row, 6].Value?.ToString();

                        // Column 7: I94
                        entry.I94Number = worksheet.Cells[row, 7].Value?.ToString();

                        // Column 8: Days Inside US (will be recalculated)
                        entry.DaysInsideUSA = _travelService.CalculateDaysInUSA(entry.EntryDate, entry.ExitDate);

                        // Column 9: Year
                        if (int.TryParse(worksheet.Cells[row, 9].Value?.ToString(), out int year))
                            entry.Year = year;

                        // Column 7: Mode (if available in later columns)
                        entry.Mode = worksheet.Cells[row, 7].Value?.ToString();

                        entries.Add(entry);
                    }
                    catch (Exception ex)
                    {
                        // Log error and continue with next row
                        Console.WriteLine($"Error processing row {row}: {ex.Message}");
                    }
                }
            }

            return Task.FromResult(entries);
        }
    }
}
