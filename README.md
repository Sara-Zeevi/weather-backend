# Weather Application

**Frontend:** Angular 19 (Standalone Components)  
**Backend:** C# .NET 8 WebAPI  

## Description
Real-time weather dashboard that fetches current weather data for a given city and logs the data in-memory.  
Demonstrates modular architecture with separation of concerns: Controllers without direct business logic, isolated services, and DTO mapping.

## Features
- Fetch current weather data from a public API (e.g., OpenWeatherMap)
- Store recent weather logs (last 100 entries)
- Automatic UI refresh every 5 minutes
- Dynamic background based on weather description
- Clean and modular code architecture

## Technologies & Libraries
- Angular 19, RxJS
- C# .NET 8 WebAPI
- Dependency Injection for services
- DTOs for data transfer
- Concurrent collections for in-memory logging
- TypeScript, HTML, SCSS

## How to Run
### Backend
1. Open `Weather.Gateway` in Visual Studio.
2. Restore NuGet packages.
3. Run the WebAPI project.

### Frontend
1. Open Angular project folder.
2. Run `npm install` (excluding node_modules in git/zip).
3. Run `ng serve` to start the frontend.

## Notes
- `node_modules` is excluded from repository/zip.
- Use environment variables for API keys.
- In-memory logs only; no database persistence.
