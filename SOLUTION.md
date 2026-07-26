# Solution Documentation

**Candidate Name:** Arushi Agarwal
**Completion Date:** 26.07.2026

---

## Problems Identified

1. Business logic, data access, and API concerns were too tightly coupled, making maintenance and testing difficult.
2. Database code was not well-structured. I fixed it using Entity Framework + migrations + repository pattern.
3. Error handling was inconsistent and not standardized for API consumers.
4. Security concerns existed around auth setup and secret handling.
5. Unit tests were minimal and did not verify core controller/service behavior.

---

## Architectural Decisions

1. Introduced layered structure:
	 - Controllers for HTTP concerns
	 - Services for business rules
	 - Repositories for persistence
2. Adopted Entity Framework Core with SQLite and migrations for maintainable schema evolution.
3. Added dependency injection boundaries with interfaces (`ITodoService`, `ITodoRepository`).
4. Standardized error responses using middleware.
5. Added Serilog for structured logging to console and rolling files.
6. Implemented minimal JWT bearer authentication:
	 - `POST /api/auth/login` issues access token
	 - TODO endpoints require bearer token
7. Introduced DTO separation under `Models/Requests` and `Models/Responses` and moved entity models to `Models/Entities`.
8. Updated endpoints to proper REST methods: POST (create), GET (read), PUT (update), and DELETE (delete).

---

## Trade-offs

1. Prioritized clean, correct, and easy-to-explain code.
2. Kept auth minimal: JWT login and token validation only.
3. Deferred advanced auth features (refresh, revocation, role matrix) to keep scope focused.
4. Used demo credentials for local testing.
5. Made auto-migration optional: easy local setup, safer production behavior.

---

## Security and Production Risk Mitigation

1. Removed hardcoded JWT secrets and demo credentials from shared config.
2. Added startup validation for missing/invalid JWT settings.
3. Enforced a minimum JWT signing key length.
4. Disabled automatic migrations by default.
5. Enabled migration-on-startup only in development through `Database:ApplyMigrationsOnStartup`.

---

## How to Run

### Prerequisites
- .NET 8 SDK

### Build
```bash
dotnet build TodoApi.sln
```

### Run
```bash
cd TodoApi
dotnet run
```

Optional (if you want startup migration enabled outside Development):
```bash
set Database__ApplyMigrationsOnStartup=true
```

Set JWT configuration via environment variables for non-development environments:
```bash
set Jwt__Issuer=TodoApi
set Jwt__Audience=TodoApiClient
set Jwt__Key=your-very-long-secure-key-at-least-32-chars
set Jwt__DemoUsername=admin
set Jwt__DemoPassword=admin123
```

### Test
```bash
dotnet test TodoApi.Tests/TodoApi.Tests.csproj
```

---

## API Documentation

### Authentication

#### Login
```
Method: POST
URL: /api/auth/login
Request Body:
{
	"username": "admin",
	"password": "admin123"
}
Response: 200 OK
{
	"accessToken": "<jwt>",
	"expiresAtUtc": "2026-07-26T12:34:56Z"
}

Other possible responses: 400 Bad Request, 401 Unauthorized
```

### TODO Endpoints (Bearer token required)

#### Create TODO
```
Method: POST
URL: /api/todos
Request Body:
{
  "title": "Buy milk"
}
Response: 201 Created
{
  "id": 1,
  "title": "Buy milk",
  "description": null,
  "isCompleted": false,
  "createdAt": "2026-07-26T10:00:00Z"
}

Other possible responses: 400 Bad Request, 401 Unauthorized
```

#### Get TODO(s)
```
Method: GET
URL: /api/todos
Response: 200 OK

[
  {
    "id": 1,
    "title": "Buy milk",
    "description": null,
    "isCompleted": false,
    "createdAt": "2026-07-26T10:00:00Z"
  }
]

Method: GET
URL: /api/todos/{id}
Response: 200 OK
{
  "id": 1,
  "title": "Buy milk",
  "description": null,
  "isCompleted": false,
  "createdAt": "2026-07-26T10:00:00Z"
}

Other possible responses: 401 Unauthorized, 404 Not Found
```

#### Update TODO
```
Method: PUT
URL: /api/todos/{id}
Request Body:
{
	"title": "Buy milk and bread",
	"description": "From nearby store",
	"isCompleted": true
}
Response: 200 OK
{
  "id": 1,
  "title": "Buy milk and bread",
  "description": "From nearby store",
  "isCompleted": true,
  "createdAt": "2026-07-26T10:00:00Z"
}

Other possible responses: 400 Bad Request, 401 Unauthorized, 404 Not Found
```

#### Delete TODO
```
Method: DELETE
URL: /api/todos/{id}
Response: 204 No Content

Other possible responses: 401 Unauthorized, 404 Not Found
```

---

## Future Improvements

1. Add in-memory caching for `GET /api/todos` to reduce repeated database reads.
2. Add rate limiting to protect APIs from too many requests.
3. Add health check endpoint so operations team can quickly verify API and database status.
4. Move demo login to a database-backed user table with hashed passwords.
5. Add integration tests for login and protected endpoints (success and failure cases).
