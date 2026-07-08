# Solution Documentation

**Candidate Name:** Hetal Leuva
**Completion Date:** 08-July-2026

---

## Problems Identified

**SQL injection.** Every query in `TodoService` was built with raw string interpolation (`$"SELECT * FROM Todos WHERE Id = {id}"`, `VALUES ('{todo.Title}', ...)`). Any client-supplied `Title`, `Description`, or `Id` was concatenated directly into SQL text, so a title like `'); DROP TABLE Todos; --` would execute as SQL. This was the most serious issue in the codebase.

**No dependency injection / no abstractions.** `TodoController` called `new TodoService()` inside every action instead of receiving `ITodoService` through the constructor. `TodoService` itself had no interface and talked to `Microsoft.Data.Sqlite` directly. This made the controller and service impossible to unit test without hitting a real SQLite file, and violated the Dependency Inversion Principle.

**Domain entity used as the API contract.** `Todo` (with `Id` and `CreatedAt`) was bound directly from the request body in `CreateTodo`, so a client could set its own `Id` and `CreatedAt` on creation. There was no separation between what the database stores and what the API accepts/returns.

**Non-RESTful routing.** All four operations were `POST` endpoints (`/api/createTodo`, `/api/getTodo`, `/api/updateTodo`, `/api/deleteTodo`) with the id and verb encoded in the body/URL segment rather than using `GET`/`POST`/`PUT`/`DELETE` and resource-based routes. This is unconventional for a JSON API and makes standard HTTP tooling (caching, idempotency semantics, REST clients) awkward to use.

**Leaking exception details.** Every action wrapped its logic in `try/catch (Exception ex) { return BadRequest(ex.Message); }`. This returns internal exception messages (potentially including SQL fragments or stack info) to the client, and misuses `400 Bad Request` for what are often `404`s or `500`s.

**No async I/O.** All database calls were synchronous, blocking a thread pool thread for the duration of each request - a scalability problem under load in ASP.NET Core.

**No input validation.** `Title` had no length/required checks; `Description` could be `null`, but `GetAllTodos`/`GetTodoById` called `reader.GetString(2)` unconditionally, which throws `InvalidCastException` on a `NULL` description. A `POST` with a missing `Title` would still be inserted.

**Fragile data reads.** `SELECT *` combined with reading columns by ordinal position (`reader.GetInt32(0)`, etc.) breaks silently if column order ever changes.

**Testing gaps.** The single test class hit a real, file-backed `todos.db` shared across every test method, with no setup/teardown or isolation - tests could pass or fail depending on execution order and prior runs (e.g. `TestGetTodo` asserts `todos.Count > 0`, which only holds if an earlier test happened to insert a row first). `Test1` asserted `true == true` and tested nothing. `ControllerTest` called `controller.CreateTodo(todo)` and only asserted the result wasn't null - no status code or value assertions. There was no negative-path coverage for validation errors, and no way to run tests without mutating a real database file.

---

## Architectural Decisions

**Layered architecture: Controller → Service → Repository → EF Core.** `TodosController` now only translates HTTP concerns (routes, status codes) and delegates to `ITodoService`. `TodoService` holds business rules (trimming input, throwing `TodoNotFoundException`) and depends on `ITodoRepository`, not on SQL. `TodoRepository` is the only class that talks to the database, via `TodoDbContext` (EF Core). Each layer is defined behind an interface (`ITodoService`, `ITodoRepository`) and wired up via constructor injection in `Program.cs`, which is what makes each layer independently unit-testable.

**EF Core instead of raw ADO.NET.** Switching from `Microsoft.Data.Sqlite` to `Microsoft.EntityFrameworkCore.Sqlite` eliminates the SQL injection surface entirely (EF Core parameterizes all generated SQL) and removes the ordinal-based manual mapping code. It also gives an easy path to migrations later and pairs naturally with the EF Core InMemory provider for fast repository tests.

**DTOs separate from the entity.** `CreateTodoRequest`, `UpdateTodoRequest`, and `TodoResponse` (in `TodoApi/Dtos`) replace binding directly to the `Todo` entity. Clients can no longer set `Id` or `CreatedAt`; those are always server-assigned. `[ApiController]` + `DataAnnotations` on the DTOs give automatic `400` responses with field-level errors for invalid input, with no manual validation code in the controller.

**RESTful resource routing.** Endpoints are now `GET/POST/PUT/DELETE /api/todos[/{id}]`, matching standard REST conventions: `201 Created` with a `Location` header on create, `200 OK` on successful get/update, `204 No Content` on delete, `404 Not Found` when an id doesn't exist. This is a breaking change from the original `/api/createTodo` etc. routes - see Trade-offs.

**Centralized exception handling.** `ExceptionHandlingMiddleware` catches `TodoNotFoundException` and maps it to `404`, and catches everything else and maps it to a generic `500` with a logged (but not client-exposed) exception. No controller action needs its own `try/catch` anymore, and internal error details never reach the client.

**Custom domain exception for "not found".** `TodoNotFoundException` lets the service layer express intent ("this id doesn't exist") without returning magic values like `null` or `false` that the caller must remember to check - the middleware guarantees a consistent `404` wherever it's thrown.

**Async all the way through.** `ITodoRepository`/`ITodoService` methods are all `Task`-returning and use EF Core's async APIs (`ToListAsync`, `SaveChangesAsync`, etc.), so requests no longer block a thread pool thread on I/O.

---

## Trade-offs

- **`Database.EnsureCreated()` instead of EF Core migrations.** For a small interview-scope project this avoids checking in a `Migrations/` folder and keeps `dotnet run` a one-step process. In a real production system I'd replace this with proper migrations (`dotnet ef migrations add InitialCreate`) so schema changes are versioned and reviewable.
- **Manual DTO↔entity mapping instead of AutoMapper.** With only three DTOs, a hand-written extension method (`TodoMappingExtensions.ToResponse`) is simpler to read and debug than configuring a mapping library, at the cost of some boilerplate if the model grows significantly.
- **Kept the original file/class names where reasonable** (e.g. `TodoService`, `Todo` entity) rather than renaming everything, to keep the diff focused on structural/security fixes rather than a full rewrite. I did rename `TodoController.cs` → `TodosController.cs` to match the new class name and plural resource routing convention.
- **REST routes are a breaking API change.** I prioritized correct, idiomatic REST design over backward compatibility with the original `/api/createTodo`-style routes, since the exercise asked for production-quality architecture. A real migration would likely version the API (`/api/v2/todos`) or run both route sets in parallel during a transition period.
- **EF Core InMemory provider for repository tests** rather than SQLite's own in-memory mode. It's faster and simpler to wire up per-test, at the cost of not being byte-for-byte identical to the SQLite provider's SQL translation - acceptable here since the repository logic itself is simple LINQ, not raw SQL.
- **No authentication/authorization** was added. The original API had none, and adding auth wasn't in scope for "refactor the existing functionality" - it's called out below under Future Improvements instead.

---

## How to Run

### Prerequisites
- .NET 8.0 SDK

### Build
```bash
dotnet build
```
(Run from the repository root, or `cd TodoApi && dotnet build`.)

### Run
```bash
cd TodoApi
dotnet run
```
The API starts at the URL printed in the console (see `TodoApi/Properties/launchSettings.json`, typically `http://localhost:5164`). Swagger UI is available at `http://localhost:5164/swagger` in the Development environment. A `todos.db` SQLite file is created automatically in the `TodoApi` working directory on first run.

### Test
```bash
dotnet test
```
(Run from the repository root, or `cd TodoApi.Tests && dotnet test`.) Tests do not touch `todos.db` - service tests mock `ITodoRepository`, controller tests mock `ITodoService`, and repository tests use a fresh EF Core InMemory database per test.

> **Note:** I was not able to run `dotnet build` / `dotnet test` myself in this environment (no .NET SDK / network access to install one available in the sandbox used to write this solution). The code was written and reviewed carefully for correctness, but please run the above commands to confirm before relying on it - let me know if anything doesn't compile and I'll fix it immediately.

---

## API Documentation

Base URL: `/api/todos`

### Create TODO
```
Method: POST
URL: /api/todos
Request Body:
{
  "title": "Buy milk",
  "description": "2% milk, one gallon",
  "isCompleted": false
}
Response: 201 Created (Location: /api/todos/{id})
{
  "id": 1,
  "title": "Buy milk",
  "description": "2% milk, one gallon",
  "isCompleted": false,
  "createdAt": "2026-07-08T12:00:00Z"
}

Validation error -> 400 Bad Request if "title" is missing/empty or exceeds 200 characters.
```

### Get TODO(s)
```
Method: GET
URL: /api/todos
Response: 200 OK
[
  { "id": 1, "title": "Buy milk", "description": "2% milk", "isCompleted": false, "createdAt": "2026-07-08T12:00:00Z" }
]

Method: GET
URL: /api/todos/{id}
Response: 200 OK (same shape as above, single object)
         404 Not Found if no todo with that id exists
```

### Update TODO
```
Method: PUT
URL: /api/todos/{id}
Request Body:
{
  "title": "Buy oat milk",
  "description": "2% milk, one gallon",
  "isCompleted": true
}
Response: 200 OK
{
  "id": 1,
  "title": "Buy oat milk",
  "description": "2% milk, one gallon",
  "isCompleted": true,
  "createdAt": "2026-07-08T12:00:00Z"
}

404 Not Found if no todo with that id exists. 400 Bad Request on validation errors.
```

### Delete TODO
```
Method: DELETE
URL: /api/todos/{id}
Response: 204 No Content
         404 Not Found if no todo with that id exists
```

---

## Future Improvements

- **EF Core migrations** in place of `EnsureCreated()`, with a `Migrations/` folder checked into source control.
- **Pagination** on `GET /api/todos` (e.g. `?page=1&pageSize=20`) - it currently returns the entire table, which won't scale.
- **Filtering/sorting** (`?isCompleted=true`, `?sortBy=createdAt`) now that the repository layer makes this easy to add without touching the controller.
- **Authentication/authorization** (e.g. JWT bearer auth) plus per-user ownership of todos, since currently anyone can read/modify any item.
- **Optimistic concurrency** (a `RowVersion`/`ConcurrencyToken` column) to avoid silently overwriting concurrent updates to the same todo.
- **Integration tests** using `WebApplicationFactory<Program>` against a real (temp-file or SQLite in-memory) database, in addition to the current unit tests, to exercise the full HTTP pipeline including the exception middleware and model validation.
- **Structured logging/observability** (e.g. correlation IDs, request logging middleware, health check endpoint at `/healthz`).
- **API versioning** if/when the contract needs to change again, so existing clients aren't broken.
- **Rate limiting** and stricter `AllowedHosts`/CORS configuration before any public deployment.
