# Solution Documentation

**Candidate Name:** Gauri Kale  
**Completion Date:** 9-07-2026

---

## Problems Identified

During review of the current implementation I found the following issues:

- Inefficient EF Core usage
- Missing Dependency Injection so making code hard to test and tightly coupled
- As classes are not following the SOLID principles and also tightly coupled, it is hard to maintain
- Lack of a DbContext configuration


---

## Architectural Decisions

- Project is organized with clear separation of concerns:
  - `Controllers` handle HTTP and request/response mapping.
  - `Services` contain business logic 
  - `Interfaces` and data access orchestration (`IToDoServices` / `TodoService`).
  - `Data` contains EF Core `ToDoDbContext`.
  - `Models` contain domain DTOs/entities.
- Technology choices:
  - .NET 8, ASP.NET Core Web API
  - EF Core as ORM with `DbContext` and `DbSet<Todo>`
- Patterns:
  - Dependency Injection for `ToDoDbContext` and `IToDoServices`
  - Service layer pattern to isolate controller
- Rationale:
  - This structure improves testability, maintainability, and separates responsibilities making it easier to further change the functionlity.


---

## Trade-offs

Prioritized correctness : fixes minimized breaking changes (kept synchronous EF calls instead of converting to async to limit scope/time).
- Deferred:
  - Full async conversion (e.g., `SaveChangesAsync`, `ToListAsync`) to a follow-up task.
  - input validation
- Alternatives considered:
  - Introducing DTOs/AutoMapper — deferred to keep PR small.
  - Switching to paging for GetAll


---

## How to Run

### Prerequisites
- .NET 8 SDK
- Local DB configured (SQLite/SQL Server as configured in `Program.cs`)
- Visual Studio 2026 or `dotnet` CLI

### Build
dotnet build TodoApi.sln

### Run
dotnet run --project TodoApi

### Test
dotnet test

---

## API Documentation

### Endpoints

#### Create TODO
```
Method: POST
URL: /api/createTodo
Request Body:  { "title": "A", "description": "B", "isCompleted": false }
Response: 200 OK
```

#### Get TODO(s)
```
Method: 
URL: /api/getTodo
```

#### Update TODO
```
Method: 
URL:  /api/updateTodo
Request Body: {"id": 1, "title": "AA", "description": "BB", "isCompleted": false }
Response: 200 OK/ 404 Not Found
```

#### Delete TODO
```
Method: 
URL: /api/deleteTodo
Request: "id": 1
Response:  200 OK/ 404 Not Found
```

---

## Future Improvements

- Convert EF operations to async to improve scalability.
- Replace POST-based reads with RESTful GET endpoints.
- Add request validation and model binding.
- Introduce DTOs and AutoMapper to separate API.
- Proper error handling and logging middleware instead of try/catch
- Add pagination and filtering
- Add unit and integration tests for controller and service layers.
- avoid returning exception messages to clients.

