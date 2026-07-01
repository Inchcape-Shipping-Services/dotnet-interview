# Solution Documentation

**Candidate Name:** Akhilesh Patidar  
**Completion Date:** 2026-07-01

---

## Problems Identified

### Security
- **SQL Injection:** All queries in `TodoService` used raw string interpolation (`$"...'{todo.Title}'..."`), allowing arbitrary SQL execution through any user-supplied field.

### Architecture & Design
- **No Dependency Injection:** The controller instantiated `new TodoService()` in every action method, tightly coupling the controller to the concrete implementation.
- **No service interface:** Without an `ITodoService` abstraction, unit testing the controller or swapping implementations was impossible.
- **Hardcoded connection string:** `"Data Source=todos.db"` was duplicated in both `Program.cs` and `TodoService.cs`, not sourced from configuration.
- **Database init coupled to Program.cs:** Schema creation was a local function in the entry point, unreachable by tests.

### API Design
- **Non-RESTful endpoints:** All 4 operations used POST with verb-based URLs (`/api/createTodo`, `/api/getTodo`, etc.) instead of resource-oriented routes with proper HTTP methods.
- **Request DTOs in controller file:** `GetTodoRequest`, `UpdateTodoRequest`, `DeleteTodoRequest` were defined inline at the bottom of the controller.

### Code Quality
- **No input validation:** Title could be null, empty, or arbitrarily long.
- **Generic exception handling:** Every action caught `Exception` and returned `BadRequest`, masking server errors as client errors.
- **Nullable warnings:** Project enabled `<Nullable>enable</Nullable>` but model properties weren't properly annotated, producing 5 compiler warnings.
- **UpdateTodo race condition:** The controller did a separate `GetTodoById` check before updating, allowing the todo to be deleted between the check and the update.

### Testing
- **Tests depended on real on-disk database** that didn't exist when running outside the app — 5 of 7 tests failed with "no such table."
- **Meaningless assertions:** `Test1` asserted `Assert.True(true)`. `TestGetTodo` assumed pre-existing data.
- **No test isolation:** Tests shared the same SQLite file and depended on execution order.

---

## Architectural Decisions

### ITodoService interface + Dependency Injection
Extracted `ITodoService` and registered it as **Scoped** in the DI container. The controller receives it via constructor injection. This follows the standard ASP.NET Core pattern and enables unit testing with alternative implementations.

### Parameterized SQL queries
Replaced all string interpolation with `command.Parameters.AddWithValue()`. This eliminates SQL injection at the data access layer without requiring an ORM.

### Connection string from configuration
Moved the connection string to `appsettings.json` under `ConnectionStrings:TodoDb`. The service accepts it via constructor parameter, making it environment-configurable and testable.

### RESTful resource-oriented routes
Converted to standard REST conventions:
- Resource-based URL (`/api/todos`) with proper HTTP verbs
- Route parameters for entity identification (`/api/todos/{id}`)
- Proper status codes (201 Created, 204 No Content, 404 Not Found)

### Model validation via DataAnnotations
Used `[Required]` and `[StringLength]` on `Todo.Title` with `[ApiController]` automatic model validation. No additional packages needed.

### In-memory SQLite for tests
Each test gets a unique in-memory database via `Data Source={guid};Mode=Memory;Cache=Shared`. A keeper connection stays open during the test to prevent the database from being garbage-collected between service method calls.

### UpdateTodo returns null for non-existent IDs
Changed `UpdateTodo` to return `Todo?` and check `rowsAffected == 0`. This eliminates the race condition from the original separate GetById + Update pattern.

---

## Trade-offs

- **Kept raw ADO.NET over EF Core:** The project uses direct SQLite queries rather than Entity Framework. This keeps the dependency footprint small and avoids the complexity of an ORM for a simple CRUD API. The trade-off is more boilerplate in the data access layer.
- **Service-layer tests only, no integration tests:** Tests cover `TodoService` directly with in-memory SQLite. Controller-level integration tests (via `WebApplicationFactory`) would provide more coverage but were deferred to keep scope appropriate.
- **No repository pattern:** With only one entity and simple queries, a separate repository layer would be unnecessary abstraction. The service handles both business logic and data access.
- **Scoped over Singleton registration:** `TodoService` is stateless and could be a singleton, but Scoped is the conventional choice and leaves room for per-request state in the future.

---

## How to Run

### Prerequisites
- .NET 8.0 SDK

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run --project TodoApi
```
The API will be available at `http://localhost:5164`. Access Swagger UI at `http://localhost:5164/swagger`.

### Test
```bash
dotnet test
```

---

## API Documentation

### Endpoints

#### Create TODO
```
Method: POST
URL: /api/todos
Request Body:
{
  "title": "Buy groceries",
  "description": "Milk, eggs, bread"
}
Response: 201 Created
{
  "id": 1,
  "title": "Buy groceries",
  "description": "Milk, eggs, bread",
  "isCompleted": false,
  "createdAt": "2026-07-01T12:00:00Z"
}
```

#### Get All TODOs
```
Method: GET
URL: /api/todos
Response: 200 OK
[
  {
    "id": 1,
    "title": "Buy groceries",
    "description": "Milk, eggs, bread",
    "isCompleted": false,
    "createdAt": "2026-07-01T12:00:00Z"
  }
]
```

#### Get TODO by ID
```
Method: GET
URL: /api/todos/{id}
Response: 200 OK (or 404 Not Found)
{
  "id": 1,
  "title": "Buy groceries",
  "description": "Milk, eggs, bread",
  "isCompleted": false,
  "createdAt": "2026-07-01T12:00:00Z"
}
```

#### Update TODO
```
Method: PUT
URL: /api/todos/{id}
Request Body:
{
  "title": "Buy groceries",
  "description": "Milk, eggs, bread, butter",
  "isCompleted": true
}
Response: 200 OK (or 404 Not Found)
```

#### Delete TODO
```
Method: DELETE
URL: /api/todos/{id}
Response: 204 No Content (or 404 Not Found)
```

---

## Future Improvements

- **Integration tests** with `WebApplicationFactory<Program>` to test the full HTTP pipeline including model validation, routing, and serialization
- **Pagination** on GET /api/todos with `?page=1&pageSize=10` query parameters
- **Structured logging** with Serilog for better observability
- **Health check endpoint** (`/health`) for monitoring
- **Repository pattern** if data access grows more complex or a second data store is introduced
- **Docker support** with a Dockerfile and docker-compose for consistent environments
- **Global exception handling middleware** for structured error responses in production
