# BookShopSqlServer

ASP.NET Core 8 Web API for a Book Shop using SQL Server.

## Tech stack
- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core (SQL Server)
- PayPal integration

## Project structure
- Controllers/: API controllers (e.g., PayPalController)
- Models/: EF Core entities and ApplicationDbContext
- Program.cs: app configuration and middleware

## Getting started
1. Prerequisites:
   - .NET SDK 8
   - SQL Server instance
2. Configure connection string in ppsettings.Development.json.
3. Apply EF Core migrations (if present) or create database.
4. Run:
   `powershell
   dotnet restore
   dotnet build
   dotnet run
   `

## Deployment
- Configure production ppsettings.json and environment variables.

## License
MIT
