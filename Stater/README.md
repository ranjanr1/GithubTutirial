# USA Travel Tracker

A comprehensive .NET 8.0 Web Application for tracking entry and exit dates from USA and calculating the number of days spent inside the United States.

## Features

### Core Functionality
- ✈️ **Track Travel History**: Record entry and exit dates for all your USA visits
- 📊 **Automatic Calculations**: Automatically calculates days spent inside USA for each trip
- 📈 **Summary Statistics**: View total trips, total days, and breakdowns by year and visa type
- 📁 **Excel Import**: Import existing travel history from Excel files
- 🔍 **Data Management**: Full CRUD operations for travel entries

### Technical Features
- **RESTful API**: Complete API with Swagger documentation
- **Modern UI**: Responsive web interface built with Bootstrap 5
- **Database**: SQLite database for easy setup and portability
- **Real-time Updates**: JavaScript-powered dynamic interface
- **Data Validation**: Server-side and client-side validation

## Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Database**: SQLite with Entity Framework Core
- **UI**: Razor Pages with Bootstrap 5
- **Icons**: Bootstrap Icons
- **Excel Processing**: EPPlus library
- **API Documentation**: Swagger/OpenAPI

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- Any modern web browser

### Installation & Running

1. **Clone or navigate to the project directory**
   ```bash
   cd "C:\Rohit\Learning\Stater"
   ```

2. **Restore dependencies** (if needed)
   ```bash
   dotnet restore
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Access the application**
   - Web UI: https://localhost:5001 (or http://localhost:5000)
   - API Documentation: https://localhost:5001/swagger

## Usage Guide

### Adding Travel Entries Manually

1. Click "Add New Entry" button on the home page
2. Fill in the required information:
   - Visa Type (e.g., H1B, L1B, F1, etc.)
   - Entry Date
   - Exit Date
   - Optional: Passport Number, I-94 Number, I-797 Number
3. Click "Save Entry"
4. Days inside USA will be calculated automatically

### Importing from Excel

1. Click "Import from Excel" button
2. Select your Excel file (.xlsx format)
3. The file should have the following columns:
   - No, Visa Type, Entry Date, Exit Date, Passport, I797, I94, Days Inside US, Year
4. Click "Import"
5. The system will process and import all valid entries

### Viewing Statistics

The dashboard shows:
- **Total Trips**: Number of times you've traveled to USA
- **Total Days in USA**: Cumulative days spent in USA
- **First Entry**: Your earliest entry date
- **Last Exit**: Your most recent exit date

## API Endpoints

### Travel Entries
- `GET /api/travel` - Get all travel entries
- `GET /api/travel/{id}` - Get specific entry
- `POST /api/travel` - Create new entry
- `PUT /api/travel/{id}` - Update entry
- `DELETE /api/travel/{id}` - Delete entry

### Statistics & Reports
- `GET /api/travel/summary` - Get summary statistics
- `GET /api/travel/year/{year}` - Get entries for specific year

### Import
- `POST /api/travel/import` - Import from Excel file

## Project Structure

```
USATravelTracker/
├── Controllers/          # API Controllers
│   └── TravelController.cs
├── Data/                # Database Context
│   └── TravelDbContext.cs
├── Models/              # Domain Models
│   ├── TravelEntry.cs
│   └── TravelSummary.cs
├── Services/            # Business Logic
│   ├── ITravelService.cs
│   ├── TravelService.cs
│   ├── IExcelImportService.cs
│   └── ExcelImportService.cs
├── Pages/               # Razor Pages
│   ├── Index.cshtml
│   └── Shared/
│       └── _Layout.cshtml
├── wwwroot/             # Static Files
│   └── js/
│       └── travel-tracker.js
└── Program.cs           # Application Entry Point
```

## Database

The application uses SQLite database (`traveltracker.db`) which is created automatically on first run. No manual database setup is required.

### Database Schema

**TravelEntries Table:**
- Id (Primary Key)
- No (Optional entry number)
- VisaType (Required)
- EntryDate (Required)
- ExitDate (Required)
- PassportNumber
- I797Number
- I94Number
- DaysInsideUSA (Calculated)
- Year
- Mode
- Notes
- CreatedDate
- ModifiedDate

## Calculation Logic

Days inside USA are calculated as:
```
Days = (Exit Date - Entry Date) + 1
```
This includes both the entry and exit days in the calculation.

## Excel File Format

Your Excel file should follow this structure:

| No | Visa Type | Entry Date | Exit Date | Passport | I797 | I94 | Days Inside US | Year |
|----|-----------|------------|-----------|----------|------|-----|----------------|------|
| 1  | H1B       | 3/12/2023  | 12/19/2023| ABC123   | ...  | ... | 283            | 2023 |

## Development

### Building for Production
```bash
dotnet publish -c Release
```

### Running Tests
```bash
dotnet test
```

## Troubleshooting

### Database Issues
If you encounter database issues, delete `traveltracker.db` and restart the application. A new database will be created automatically.

### Excel Import Issues
- Ensure your Excel file is in `.xlsx` format (not `.xls`)
- Verify that date columns contain valid dates
- Check that Entry Date is before Exit Date

## License

This project is provided as-is for educational and personal use.

## Support

For issues or questions, please refer to the API documentation at `/swagger` endpoint when the application is running.

---

**Built with ❤️ using .NET 8.0**
