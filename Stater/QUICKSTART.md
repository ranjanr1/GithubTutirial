# USA Travel Tracker - Quick Start Guide

## Application Successfully Built! ✅

Your .NET Core Web Application for tracking USA travel history is now ready to use!

## Access the Application

The application is currently running at:
- **Web UI**: http://localhost:5117
- **API Documentation (Swagger)**: http://localhost:5117/swagger

## What Has Been Created

### 1. Complete Web Application
✅ ASP.NET Core 8.0 Web Application with Razor Pages
✅ RESTful API with full CRUD operations
✅ SQLite Database (automatically created)
✅ Modern, responsive UI with Bootstrap 5
✅ Excel Import functionality

### 2. Features Implemented

#### Core Functionality
- **Add Travel Entries**: Manually add entry/exit dates
- **View Travel History**: See all your USA trips in a table
- **Statistics Dashboard**: 
  - Total number of trips
  - Total days spent in USA
  - First entry date
  - Last exit date
- **Excel Import**: Import your existing "Travel History.xlsx" file
- **Automatic Calculations**: Days in USA calculated automatically

#### Data Tracked
- Visa Type (H1B, L1B, F1, etc.)
- Entry Date
- Exit Date
- Passport Number
- I-94 Number
- I-797 Number
- Days Inside USA (auto-calculated)
- Year
- Mode of travel
- Notes

### 3. File Structure

```
USATravelTracker/
├── Controllers/
│   └── TravelController.cs          # API endpoints
├── Data/
│   └── TravelDbContext.cs            # Database context
├── Models/
│   ├── TravelEntry.cs                # Main data model
│   └── TravelSummary.cs              # Statistics model
├── Services/
│   ├── TravelService.cs              # Business logic
│   └── ExcelImportService.cs         # Excel processing
├── Pages/
│   ├── Index.cshtml                  # Main UI
│   └── Shared/_Layout.cshtml         # Layout template
├── wwwroot/
│   └── js/travel-tracker.js          # Frontend JavaScript
├── Program.cs                        # Application startup
├── appsettings.json                  # Configuration
├── epplus.json                       # EPPlus license config
└── README.md                         # Documentation
```

### 4. Database

- **Type**: SQLite
- **File**: traveltracker.db (created in project root)
- **Auto-created**: Database is automatically created on first run

## How to Use

### Starting the Application

1. **Run the application**:
   ```bash
   dotnet run
   ```

2. **Open your browser** and navigate to:
   - http://localhost:5117

### Adding Travel Entries Manually

1. Click the **"Add New Entry"** button
2. Fill in the form:
   - Visa Type (required)
   - Entry Date (required)
   - Exit Date (required)
   - Passport Number (optional)
   - I-94 Number (optional)
   - I-797 Number (optional)
3. Click **"Save Entry"**
4. Days will be calculated automatically

### Importing from Excel

1. Click the **"Import from Excel"** button
2. Select your **"Travel History.xlsx"** file
3. Click **"Import"**
4. All valid entries will be imported automatically

### Viewing Statistics

The dashboard automatically shows:
- **Total Trips**: Count of all travel entries
- **Total Days in USA**: Sum of all days
- **First Entry**: Your earliest entry date
- **Last Exit**: Your most recent exit date

## API Endpoints

All API endpoints are documented in Swagger at: http://localhost:5117/swagger

### Main Endpoints:

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/travel | Get all travel entries |
| GET | /api/travel/{id} | Get specific entry |
| POST | /api/travel | Create new entry |
| PUT | /api/travel/{id} | Update entry |
| DELETE | /api/travel/{id} | Delete entry |
| GET | /api/travel/summary | Get summary statistics |
| GET | /api/travel/year/{year} | Get entries by year |
| POST | /api/travel/import | Import from Excel |

## Calculation Logic

**Days Inside USA Formula:**
```
Days = (Exit Date - Entry Date) + 1
```

This includes both the entry day and exit day in the calculation.

**Example:**
- Entry: March 12, 2023
- Exit: December 19, 2023
- Days = 283 days

## Excel File Format

Your Excel file should have these columns (in order):

1. No
2. Visa Type
3. Entry Date
4. Exit Date
5. Passport
6. I797
7. I94
8. Days Inside US
9. Year

**Note:** The application will recalculate "Days Inside US" automatically based on Entry and Exit dates.

## Technology Stack

- **Framework**: .NET 8.0
- **Web Framework**: ASP.NET Core with Razor Pages
- **Database**: Entity Framework Core with SQLite
- **Excel Library**: EPPlus 8.4.0
- **UI Framework**: Bootstrap 5
- **Icons**: Bootstrap Icons
- **API Documentation**: Swagger/OpenAPI

## Managing the Application

### Stop the Application
Press `Ctrl+C` in the terminal

### Restart the Application
```bash
dotnet run
```

### Rebuild the Application
```bash
dotnet build
```

### Clear Database (Start Fresh)
1. Stop the application
2. Delete the file: `traveltracker.db`
3. Restart the application (database will be recreated)

## Troubleshooting

### Port Already in Use
If you see an error about port 5117 being in use:
1. Stop any running instances
2. Or the application will use a different port automatically

### Excel Import Issues
- Ensure file is `.xlsx` format
- Check that dates are valid
- Ensure Entry Date is before Exit Date

### Database Issues
If you encounter database errors:
1. Stop the application
2. Delete `traveltracker.db`
3. Restart the application

## Next Steps

### Immediate Actions:
1. ✅ Open http://localhost:5117 in your browser
2. ✅ Try adding a test entry manually
3. ✅ Import your "Travel History.xlsx" file
4. ✅ View the statistics dashboard

### Optional Enhancements:
- Add export to Excel functionality
- Add date range filtering
- Add charts and graphs
- Add user authentication
- Deploy to Azure or other cloud platform

## Support & Documentation

- **Full README**: See README.md in project root
- **API Documentation**: http://localhost:5117/swagger (when running)
- **Source Code**: All code is well-commented and organized

---

## Summary

🎉 **Congratulations!** You now have a fully functional .NET Core Web Application for tracking your USA travel history!

**Key Features:**
✅ Track entry/exit dates
✅ Calculate days in USA automatically
✅ Import from Excel
✅ View statistics
✅ RESTful API
✅ Modern web interface
✅ SQLite database

**Currently Running On:** http://localhost:5117

Enjoy tracking your travel history! 🛫🇺🇸
