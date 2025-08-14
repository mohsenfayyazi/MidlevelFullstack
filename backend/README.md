# Events API (.NET 8 + NHibernate + SQLite)

## Prereqs
- .NET SDK 8.x
- (Optional) `sqlite3` CLI for running SQL scripts

## Project layout
- `src/Api/Api` – ASP.NET Core Web API (startup project)
- `src/Application` – Application services (IEventService, ITicketService)
- `src/Infrastructure` – NHibernate session factory, repositories, **attribute mappings** (`Maps.cs`)
- `src/db/app.db` – SQLite database file
- `Sql Script src/db/indices.sql`
- `tests/Application.Tests` – Unit tests (services)

## Configure
Connection string is in `src/Api/Api/appsettings.Development.json`:
```json
{
  "Database": {
    "ConnectionString": "Data Source=../../db/app.db;Cache=Shared"
  }
}

