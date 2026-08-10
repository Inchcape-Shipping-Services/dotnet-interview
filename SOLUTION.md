# Solution Documentation

**Candidate Name:** Mohini Arun Kanawade  
**Completion Date:** 10/08/2026

---

## Problems Identified

_Describe the issues you found in the original implementation. Consider aspects like:_
- Architecture and design patterns
- Code quality and maintainability
- Security vulnerabilities
- Performance concerns
- Testing gaps

1. Raw string SQL with interpolation (SQL injection) and controllers created new TodoService instances.
2. Blocking ADO.NET calls on request thread.
3. Manual DB init with raw CREATE TABLE; no migrations.
4. Controllers instantiated services manually.
5. Non-standard route names and inline DTO classes duplicated in controller.
6. No response/compressed caching.
7. Swagger UI lacked Bearer support; no authentication.
8. Unhandled exceptions returned HTML or no consistent JSON response.
9. Insufficient structured logs.

---

## Architectural Decisions

_Explain the architecture you chose and why. Consider:_
- Design patterns applied
- Project structure changes
- Technology choices
- Separation of concerns

Architecture High level changes:
•	HTTP layer: ASP.NET Core controllers (RESTful routes under /api/todo).
•	Business layer: services (ITodoService / TodoService) that implement use-cases.
•	Persistence: EF Core DbContext (TodoDbContext) with migrations and SQLite for local dev.
•	Cache: IDistributedCache (StackExchange.Redis in production) with a stamp-based key strategy.
•	Cross-cutting: middleware for global exception handling, compression, response caching, authentication, and logging.
•	Auth: JWT Bearer tokens issued by AuthenticationController.
•	Secrets: appsettings.json for development, Azure Key Vault (DefaultAzureCredential) for non-dev.
•	Tests: unit tests split into Services and Controllers, use EF InMemory + Moq.

Design Pattern:
•	Dependency Injection (DI): all services/controllers take dependencies via constructor DI — makes code testable and modular.
•	Unit of Work + ORM: EF Core DbContext serves as Unit of Work and tracks changes (async APIs used).
•	Service layer pattern: TodoService encapsulates business logic and orchestration (keeps controllers thin).
•	Middleware pipeline: GlobalExceptionHandlingMiddleware implements a cross-cutting concern using ASP.NET Core middleware pattern.
•	DTOs : TodoDto and request DTOs separate public API contract from persistence model to avoid overposting.

Project structure changes:
•	Clear folder separation: Controllers, Services, Data, Models, Middleware, Swagger, Tests — improves discoverability and reduces coupling.
•	Tests split into Services and Controllers projects/files: makes focused unit testing easier and speeds up test runs.
•	Centralized configuration binding (CacheSettings, JwtSettings) and DI registration in Program.cs keeps startup explicit and easy to review.
•	Swagger enhancements and example filters live in their own folder to keep developer UX code separate.

Technology choices:
•	.NET 8 / ASP.NET Core: modern LTS platform, good performance and community ecosystem.
•	EF Core + SQLite (dev): quick development and migrations support; EF gives parameterization/safety and async I/O.
•	StackExchange.Redis (IDistributedCache): production-ready distributed cache for multi-instance deployments.
•	JWT Bearer (Microsoft.AspNetCore.Authentication.JwtBearer): lightweight, stateless auth that integrates with Swagger and is portable.
•	Azure Key Vault + Azure.Identity: secure secret management for non-development environments, integrates with DefaultAzureCredential.
•	Swashbuckle (Swagger): API discoverability and the ability to test auth-protected endpoints during development.
•	xUnit + Moq + EF InMemory: fast unit testing with mocking and in-memory DB for deterministic service tests.

Separation of concern:
•	Controllers: translate HTTP requests to DTOs, enforce routes and authorization, return HTTP responses. They remain thin — delegate work to services.
•	Services: encapsulate business rules, coordinate persistence, caching and stamping. They do not know about HTTP.
•	Data layer (DbContext): persistence, query composition, migrations — single source for DB schema and persistence concerns.
•	Caching layer: ICacheKeyProvider + IStampService manage key composition and invalidation; controllers/services only request keys or bump stamp, they don't manage raw keys.
•	Middleware: handle cross-cutting concerns (error handling, logging, compression, auth) across all endpoints.

---

## Trade-offs

_Discuss compromises you made and the reasoning behind them. Consider:_
- What did you prioritize?
- What did you defer or simplify?
- What alternatives did you consider?

• Repository pattern: I did not add a full ITodoRepository layer. 
  Reason: EF DbContext already gives a clear UoW and query API; adding a pass-through repository would increase boilerplate and force many test changes without immediate benefit. Can add later if you want stronger DAL abstraction.
• Full auth/user management: I used a simple AuthenticationController with demo credentials and JWT. 
  Reason: implementing a secure user store, refresh tokens, and role-based claims (or ASP.NET Identity) is important but higher effort and orthogonal to core API work; left for next iteration.
• Stamp implementation detail: used GUID stamp in Redis (logical invalidation). 
  Reason: simplest, portable approach. Switching to Redis INCR (numeric stamp) and a local cached stamp is a small optimization I deferred for lower implementation cost now.
• Observability and ops: deferred OpenTelemetry traces, metrics, and a full logging sink (Seq/AppInsights). Added console logging and structured messages.
• Security hardening: demo Jwt key is in appsettings for Development; Key Vault support added for non-dev, but rotating/seeding production secrets, HSM, certificate management, and security scans were deferred.
• Performance profiling: I added async + caching, but did not run targeted profiling or micro-optimizations (allocation reductions, DB index analysis) — those require load testing and measurement.

---

## How to Run

### Prerequisites
[List required software, versions, etc.]
.NET 8 SDK

### Build
```bash
# Add your build commands
dotnet restore
dotnet build TodoApi.sln --configuration Debug
```

### Run
```bash
# Add your run commands
# Use Development to read appsettings.json values locally
$env:ASPNETCORE_ENVIRONMENT = "Development"

# Run the API
dotnet run --project TodoApi/TodoApi.csproj
```

### Test
```bash
# Add your test commands
dotnet test TodoApi.sln
```

---

## API Documentation

### Endpoints

#### Create TODO
```
Method: POST
URL: /api/todo
Headers: Authorization: Bearer <token>
Request Body:  { "title": "Buy milk", "description": "2 liters, whole milk", "isCompleted": false }
Response: 200 Ok
```

#### Get TODO(s)
```
Method: GET
URL: /api/todo/1
Headers: Authorization: Bearer <token>
Request:  None
Response: 200 OK { "id": 1, "title": "Buy milk", "description": "2 liters, whole milk", "isCompleted": false, "createdAt": "2026-08-10T12:34:56Z" }
```

#### Update TODO
```
Method: PUT
URL: /api/todo/1
Headers: Authorization: Bearer <token>
Request Body:  { "title": "Buy almond milk", "description": "1 liter, unsweetened", "isCompleted": false }
Response: { "id": 1, "title": "Buy almond milk", "description": "1 liter, unsweetened", "isCompleted": false, "createdAt": "2026-08-10T12:34:56Z" }
```

#### Delete TODO
```
Method: DELETE
URL: /api/todo/1
Headers: Authorization: Bearer <token>
Request: None
Response: { "message": "Todo deleted successfully" }
```

---

## Future Improvements

_What would you do if you had more time? Consider:_
- Additional features
- Performance optimizations
- Enhanced testing
- Better documentation
- Deployment considerations

1. I would have added test cases for middleware.
2. CI pipeline that builds, runs unit + integration tests.
3. Switch stamp to Redis INCR and cache it locally for N seconds to reduce cache reads.

