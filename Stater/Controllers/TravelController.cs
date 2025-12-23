using Microsoft.AspNetCore.Mvc;
using USATravelTracker.Models;
using USATravelTracker.Services;

namespace USATravelTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TravelController : ControllerBase
    {
        private readonly ITravelService _travelService;
        private readonly IExcelImportService _excelImportService;

        public TravelController(ITravelService travelService, IExcelImportService excelImportService)
        {
            _travelService = travelService;
            _excelImportService = excelImportService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TravelEntry>>> GetAll()
        {
            var entries = await _travelService.GetAllEntriesAsync();
            return Ok(entries);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TravelEntry>> GetById(int id)
        {
            var entry = await _travelService.GetEntryByIdAsync(id);
            if (entry == null)
                return NotFound();

            return Ok(entry);
        }

        [HttpPost]
        public async Task<ActionResult<TravelEntry>> Create(TravelEntry entry)
        {
            var createdEntry = await _travelService.AddEntryAsync(entry);
            return CreatedAtAction(nameof(GetById), new { id = createdEntry.Id }, createdEntry);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TravelEntry>> Update(int id, TravelEntry entry)
        {
            if (id != entry.Id)
                return BadRequest();

            var updatedEntry = await _travelService.UpdateEntryAsync(entry);
            return Ok(updatedEntry);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _travelService.DeleteEntryAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpGet("summary")]
        public async Task<ActionResult<TravelSummary>> GetSummary()
        {
            var summary = await _travelService.GetTravelSummaryAsync();
            return Ok(summary);
        }

        [HttpGet("year/{year}")]
        public async Task<ActionResult<IEnumerable<TravelEntry>>> GetByYear(int year)
        {
            var entries = await _travelService.GetEntriesByYearAsync(year);
            return Ok(entries);
        }

        [HttpPost("import")]
        public async Task<ActionResult<ImportResult>> ImportFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Only Excel files (.xlsx) are supported");

            try
            {
                using var stream = file.OpenReadStream();
                var entries = await _excelImportService.ImportFromExcelAsync(stream);

                // Save all imported entries
                var savedCount = 0;
                foreach (var entry in entries)
                {
                    await _travelService.AddEntryAsync(entry);
                    savedCount++;
                }

                return Ok(new ImportResult
                {
                    Success = true,
                    TotalRecords = savedCount,
                    Message = $"Successfully imported {savedCount} travel entries"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ImportResult
                {
                    Success = false,
                    TotalRecords = 0,
                    Message = $"Error importing file: {ex.Message}"
                });
            }
        }
    }

    public class ImportResult
    {
        public bool Success { get; set; }
        public int TotalRecords { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
