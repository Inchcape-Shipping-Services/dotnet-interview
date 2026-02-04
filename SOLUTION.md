# Solution Documentation

**Candidate Name:** [Pooja Sagar Bhosale]  
**Completion Date:** [4/2/2026]

---

## Problems Identified

- Database initialization and raw ADO.NET logic lived in `Program.cs`, mixing infrastructure with startup code.
- Hard-coded connection string (no configuration or environment override).
- No separation of concerns (no repository/service layer, controller responsibilities unclear).
- No global error handling; only `Console.WriteLine`.
- No centralized logging configuration.
- No unit tests or tests that exercise realistic scenarios.
- No DTOs/validation layer (risk of over-posting and tight coupling to DB schema).
---

## Architectural Decisions

- Minimal hexagonal-style separation:
  - Controllers (API surface)
  - Repository (ITodoRepository / TodoRepository) — data access with parameterized SQL
  - DatabaseInitializer — responsible for ensuring schema exists at startup
  - DTOs (CreateTodoDto / UpdateTodoDto) — explicit request models and validation
  - Middleware: global exception handling
- Why:
  - Keeps Program.cs small and testable.
  - Repository isolates DB access for easier testing and possible future swap (e.g., EF Core).
  - DTOs enforce validation and decouple API contract from DB model.
  - Global middleware centralizes error responses and logging.


## Trade-offs
  - Chose plain ADO.NET + SQLite to keep dependencies minimal and behavior explicit.
  - Repository uses parameterized queries to avoid SQL injection.

## What changed (summary)
- Moved DB initialization to `DatabaseInitializer` and registered with DI.
- Added `ITodoRepository` and `TodoRepository` for CRUD operations.
- Added DTOs and `TodosController`.
- Added `ExceptionHandlingMiddleware` and console logging configuration.
- Added `appsettings.json` and environment variable support for the connection string.
- Added unit tests:
  - Repository tests that run against a temp SQLite file.
  - Controller unit tests using Moq.

---

## How to Run
Prerequisites
- .NET 8 SDK installed
- Visual Studio 2022 (or CLI)

Configuration
- Connection string is read from `ConnectionStrings:TodoDb` in `appsettings.json`.
- Environment override: set environment variable `ConnectionStrings__TodoDb` (two underscores).
  - PowerShell:
    - $env:ConnectionStrings__TodoDb = "Data Source=C:\path\to\my.db"
  - Bash / macOS / Linux:
    - export ConnectionStrings__TodoDb="Data Source=/path/to/my.db"

From Visual Studio
- Open the solution (use __Solution Explorer__).
- Build the solution.
- Run the API via __Debug > Start Debugging__ or __Debug > Start Without Debugging__.
- Tests can be run from __Test Explorer__.

From the command line
- Build:
  - dotnet build
- Run the API:
  - dotnet run --project ./TodoApi
- Run tests:
  - dotnet test

Notes
- On first start the `DatabaseInitializer` creates the `Todos` table.
- Tests create temporary databases (repository tests) and clean them up.

## API Documentation

Base path: /api/todos

Models (response)
- TodoItem
  - id: int
  - title: string
  - description?: string | null
  - isCompleted: boolean
  - createdAt: ISO-8601 string (UTC)

Request DTOs
- CreateTodoDto
  - title (string, required, max 200)
  - description (string, optional)
- UpdateTodoDto
  - title (string, required, max 200)
  - description (string, optional)
  - isCompleted (boolean)

Endpoints

- POST /api/todos
  - Create a new TODO.
  - Request JSON:
    {
      "title": "Buy milk",
      "description": "2 liters"
    }
  - Responses:
    - 201 Created — body: created TodoItem, Location header set to GET url (/api/todos/{id})
    - 400 Validation Problem

  Example:
  curl -X POST http://localhost:5000/api/todos -H "Content-Type: application/json" -d '{"title":"Buy milk"}'

- GET /api/todos
  - Retrieve all TODOs (ordered by CreatedAt desc).
  - Responses:
    - 200 OK — array of TodoItem

  Example:
  curl http://localhost:5000/api/todos

- GET /api/todos/{id}
  - Retrieve a TODO by id.
  - Responses:
    - 200 OK — TodoItem
    - 404 Not Found

  Example:
  curl http://localhost:5000/api/todos/1

- PUT /api/todos/{id}
  - Update an existing TODO.
  - Request JSON:
    {
      "title": "Buy almond milk",
      "description": "1 liter",
      "isCompleted": true
    }
  - Responses:
    - 204 No Content — successful update
    - 400 Validation Problem
    - 404 Not Found
    - 500 Internal Server Error — update failed

  Example:
  curl -X PUT http://localhost:5000/api/todos/1 -H "Content-Type: application/json" -d '{"title":"New","isCompleted":true}'

- DELETE /api/todos/{id}
  - Delete a TODO by id.
  - Responses:
    - 204 No Content — deleted
    - 404 Not Found
    - 500 Internal Server Error — delete failed

  Example:
  curl -X DELETE http://localhost:5000/api/todos/1

Error Handling
- Unhandled exceptions are returned as a JSON error object with status 500 by the global `ExceptionHandlingMiddleware`.
- Validation errors use ASP.NET Core's standard validation responses.

---

## Unit Tests
- Tests included:
  - Repository tests (xUnit) create a temp SQLite DB and run a full create/read/update/delete workflow.
  - Controller tests use Moq to mock `ITodoRepository` and validate controller actions.
- Run:
  - dotnet test

NuGet packages used by tests (ensure referenced in test project):
- xunit, xunit.runner.visualstudio
- Moq
- Microsoft.AspNetCore.Mvc.Testing (if adding integration tests)
- Microsoft.Data.Sqlite
- Microsoft.Extensions.Configuration

---

## Future Improvements (if more time)
- Add integration tests using `WebApplicationFactory<Program>` and an ephemeral SQLite in-memory or dockerized DB.
- Use EF Core with migrations (safer schema management and easier queries).
- Add paging, filtering, sorting for GET collection endpoints.
- Add DTO -> domain mapping via AutoMapper.
- Add FluentValidation for richer request validation.
- Implement authentication/authorization (JWT) and per-user todo lists.
- Add health checks (__HealthChecks__) and readiness/liveness endpoints.
- Replace console logging with structured logging (Serilog) and forward logs to central store.
- Add OpenTelemetry tracing and metrics (Prometheus / Jaeger).
- Secure secrets and connection strings via Azure Key Vault / user secrets in development.
- Add CI pipeline to run tests and static analyzers (Roslyn analyzers, SonarCloud).
- Add rate limiting and request size limits for robustness.
- Consider soft-delete and audit fields (UpdatedAt, UpdatedBy).
