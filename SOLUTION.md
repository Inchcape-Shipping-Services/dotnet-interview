# Solution Documentation

## Problems Identified

- Data access and SQL schema management were implemented directly inside the service, coupling business logic to persistence details.
- The API controller repeated error handling logic and exposed internal models directly to HTTP responses.
- The application used synchronous SQLite access, which blocks threads and limits concurrency.
- The original project relied on a hardcoded connection string and manual database bootstrap logic.
- Tests were incomplete for list retrieval and did not enforce isolation across runs.
- The application targeted `net8.0` while the local machine had only .NET runtime 10 installed, causing runtime launch failures without explicit roll-forward support.

## Architectural Decisions

- Introduced EF Core with `TodoDbContext` for SQLite persistence and schema configuration.
- Kept a clean service boundary with `ITodoService` and `TodoService` to encapsulate business logic.
- Used DTOs for API responses via `TodoResponse`, separating internal storage from external contracts.
- Centralized error handling using an exception filter for `ArgumentException` and unexpected errors.
- Converted service methods to async to support non-blocking database operations.
- Added `RollForward` support in both projects so the original `net8.0` target can run on newer runtime installs.

## How to Run

From the repository root:

```bash
dotnet build
dotnet run --project TodoApi
```

Run tests:

```bash
dotnet test
```

If .NET 8 is not installed on the machine, the project is configured to roll forward to a newer major runtime.

## API Documentation

### Create a TODO

- Method: `POST`
- URL: `/api/todos`
- Request body:

```json
{
  "title": "Buy groceries",
  "description": "Milk, eggs, bread",
  "isCompleted": false
}
```

- Response: `201 Created`
- Response body:

```json
{
  "id": 1,
  "title": "Buy groceries",
  "description": "Milk, eggs, bread",
  "isCompleted": false,
  "createdAt": "2026-05-07T12:00:00Z"
}
```

### Get all TODOs

- Method: `GET`
- URL: `/api/todos`
- Response: `200 OK`
- Response body: array of TODO items

### Get TODO by id

- Method: `GET`
- URL: `/api/todos/{id}`
- Response:
  - `200 OK` when found
  - `404 Not Found` when not found

### Update TODO

- Method: `PUT`
- URL: `/api/todos/{id}`
- Request body:

```json
{
  "title": "Finish report",
  "description": "Update the project report",
  "isCompleted": true
}
```

- Response:
  - `200 OK` when updated
  - `404 Not Found` when id does not exist

### Delete TODO

- Method: `DELETE`
- URL: `/api/todos/{id}`
- Response:
  - `204 No Content` when deleted
  - `404 Not Found` when id does not exist

## Future Improvements

- Add integration tests for the full HTTP pipeline.
- Add support for migrations and production-ready database deployment.
- Add richer validation and problem details responses.
- Add logging, tracing, and health endpoints.
- Introduce a repository layer for further separation of persistence concerns.
