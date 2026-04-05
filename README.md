# Birthday Master (backend)

ASP.NET Core 8 Web API for tracking birthdays, gift ideas, and reminder settings. SQLite via Entity Framework Core, FluentValidation, Swagger/OpenAPI.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [dotnet-ef](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) global tool (for migrations):

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
```

## Run the API

From the solution root:

```bash
dotnet run --project src/BirthdayMaster.API
```

Open Swagger UI: `https://localhost:<port>/swagger` (see console output; with the default profile, HTTP is often `http://localhost:5172`).

On first run the app applies migrations and seeds **12 persons**, **one reminder row each**, and **multiple gift ideas** if the database is empty.

### Connection string

SQLite uses the **`Sqlite`** connection name (not `Default`) so a machine-wide SQL Server `Default` connection string does not break local runs.

`appsettings.json`:

```json
"ConnectionStrings": {
  "Sqlite": "Data Source=birthdaymaster.db"
}
```

The database file is created next to the API working directory (typically `src/BirthdayMaster.API` when using `dotnet run`).

## Add a migration

```bash
dotnet ef migrations add <MigrationName> ^
  --project src/BirthdayMaster.Infrastructure/BirthdayMaster.Infrastructure.csproj ^
  --startup-project src/BirthdayMaster.API/BirthdayMaster.API.csproj ^
  --context AppDbContext ^
  --output-dir Data/Migrations
```

(On PowerShell use backtick `` ` `` for line continuation instead of `^`.)

## Update the database

Migrations are applied automatically on startup (`DbInitializer.SeedAsync` calls `MigrateAsync`).

To apply manually:

```bash
dotnet ef database update ^
  --project src/BirthdayMaster.Infrastructure/BirthdayMaster.Infrastructure.csproj ^
  --startup-project src/BirthdayMaster.API/BirthdayMaster.API.csproj ^
  --context AppDbContext
```

## Example endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/health` | Liveness |
| GET | `/api/dashboard/summary` | Today / next 7 days / month counts, totals |
| GET | `/api/birthdays/upcoming?days=30` | Upcoming birthdays with computed fields |
| GET | `/api/birthdays/today` | Birthdays today (UTC calendar date) |
| GET | `/api/persons` | All persons (`?sortBy=nearestBirthday` or `createdDate`) |
| GET | `/api/persons/search?term=...` | Search first/last name |
| GET | `/api/persons/filter?category=...&month=...&sortBy=...` | Filter (`month` 1–12) |
| GET | `/api/persons/{id}` | Person details + gifts + reminders |
| POST | `/api/persons` | Create person (creates default reminder row) |
| PUT | `/api/persons/{id}` | Update person |
| DELETE | `/api/persons/{id}` | Delete person |
| GET/POST/PUT/DELETE | `/api/persons/{personId}/gift-ideas` | Gift ideas CRUD |
| GET/PUT | `/api/persons/{personId}/reminder-settings` | Reminder settings |

## Solution layout

- `BirthdayMaster.Domain` — entities
- `BirthdayMaster.Application` — DTOs, validators, service interfaces, `BirthdayCalculationService`
- `BirthdayMaster.Infrastructure` — EF Core (`AppDbContext`), configurations, service implementations, migrations, seeding
- `BirthdayMaster.API` — controllers, middleware, DI wiring, Swagger
- `BirthdayMaster.UnitTests` — sample tests for birthday math

## Tests

```bash
dotnet test BirthdayMaster.sln
```
