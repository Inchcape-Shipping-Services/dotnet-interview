# Solution Documentation

**Candidate Name:** Harshal Dhake
**Completion Date:** 11/01/2026

## Problems Identified

After reviewing the original codebase, I identified several critical issues that needed immediate attention.

### Security Vulnerabilities

The most critical issue was SQL injection vulnerabilities throughout the TodoService class. All database queries used string interpolation directly, which is a severe security risk. For example, queries like `SELECT * FROM Todos WHERE Id = {id}` could be exploited with malicious input.

### Architectural Issues

The original implementation lacked proper separation of concerns. The controller was directly instantiating concrete services, creating tight coupling. There was no dependency injection, making the code difficult to test and maintain. The connection string was hardcoded in multiple places, violating the DRY principle.

The code also mixed concerns by defining request DTOs directly in the controller file, which should be in a separate layer. There was no repository pattern, meaning business logic was tightly coupled with data access.

### Code Quality Issues

All database operations were synchronous, which blocks threads and reduces scalability. There was no proper error handling beyond basic try-catch blocks, and no logging infrastructure. Code duplication existed in database connection and command creation.

The Todo model had nullable Description but no proper null handling in the database layer, which could lead to null reference exceptions.

### Testing Gaps

The existing tests were minimal and problematic. They shared database state, making them non-deterministic and flaky. There was no mocking framework, so tests had real dependencies. The test structure did not follow any standard pattern like Given-When-Then, making them hard to understand.

Test coverage was extremely low, and tests were implementation-driven rather than behavior-driven. Tests did not follow the Given-When-Then structure for clarity.

## Architectural Decisions

### Repository Pattern

I implemented a repository pattern to abstract data access. This provides several benefits:

- Separation of concerns between business logic and data access
- Easier unit testing by mocking the repository interface
- Ability to swap data stores without changing business logic
- Clear contract through `ITodoRepository` interface

### Connection Factory Pattern

I introduced IDbConnectionFactory to abstract database connection creation. This was crucial for testability, allowing me to inject different connection strings for testing versus production. It also centralizes connection management and makes it easy to add connection pooling or other optimizations in the future. It also helps write unit tests for repository by allowing us to get rid of the concrete Database Connection object being used in the repository.

### Dependency Injection

All dependencies are now injected through constructors, following the Dependency Inversion Principle. This makes the code more testable, maintainable, and flexible. Services are registered using extension methods organized by architectural layers (Data, Repository, Mapper, Service, Validation, Swagger) in a static ServiceCollectionExtensions class. This provides clear separation of concerns while keeping all DI registrations in one place.

### FluentValidation with Manual Validation

I chose FluentValidation over data annotations because it provides better separation of concerns. Validators are in their own classes, making them easier to test and maintain. FluentValidation also offers more powerful validation rules and better error messages.

A ValidationService was created to resolve and execute validators, and validation is performed explicitly in controllers before processing requests. This approach gives full control over validation flow and error handling, with validation failures throwing TodoValidationException that is handled by the exception middleware.

### Mappers

I created explicit mapper classes instead of using AutoMapper. This gives full control over mapping logic since the mappings we need are small enough and straight forward, makes it easier to debug, and avoids the overhead of a mapping library for a simple use case. The ITodoMapper interface allows for easy testing and potential future enhancements.

### Async/Await Throughout

I converted all database operations to async/await, from the controller down to the repository. This improves scalability by not blocking threads during I/O operations. The entire call chain is now asynchronous.

### Configuration Management

Connection strings and other configuration values are managed through appsettings.json using IConfiguration. Magic strings have been extracted to a Constants class (ConfigurationKeys) to improve maintainability and reduce the risk of typos. The DatabaseInitializer service handles database schema creation at application startup.

### Code Quality and Standards

I implemented several standard coding practices:

- Extracted magic strings to constants
- Removed unnecessary exception handling from service layer (middleware handles it)
- Created extension methods for better code organization
- Ensured all code follows SOLID principles and clean code practices

## Project Structure

The refactored solution follows a clean, layered architecture:

```
TodoApi/
├── Constants/              # Configuration keys and constants
├── Controllers/            # API controllers (lean, no exception handling)
├── Data/                   # Data access layer (connection factory, database initializer)
├── DTOs/                   # Data transfer objects (requests and responses)
├── Exceptions/             # Custom domain exceptions
├── Extensions/             # Extension methods (DI registration)
├── Mappers/                # Mapping between DTOs and domain models
├── Middleware/             # Exception handling middleware
├── Models/                 # Domain models
├── Repositories/           # Data access repositories
├── Services/               # Business logic services
└── Validators/             # FluentValidation validators

TodoApi.Tests/              # Unit tests
```

### Key Design Patterns

- **Repository Pattern**: Abstracts data access
- **Factory Pattern**: IDbConnectionFactory for connection management
- **Dependency Injection**: All dependencies injected via constructor
- **Middleware Pattern**: Centralized exception handling

### Custom Exceptions and Centralized Error Handling

I created domain-specific exceptions like TodoNotFoundException and TodoValidationException. These provide better error semantics and allow for appropriate HTTP status code mapping. Exception handling is centralized in ExceptionHandlingMiddleware, which catches all exceptions and converts them to appropriate HTTP responses. This keeps controllers lean and focused on their primary responsibility of orchestrating service calls.

## Trade-offs

### Prioritized

I prioritized security fixes above all else. SQL injection vulnerabilities were addressed immediately using parameterized queries. This was non-negotiable for any production code.

I also prioritized testability. The connection factory and repository patterns were chosen specifically to enable comprehensive testing. While this adds some abstraction layers, the benefits in testability and maintainability outweigh the costs.

I chose to maintain 100% API compatibility. All endpoints keep the same URLs, HTTP methods, and request/response formats. This ensures no breaking changes for existing clients.

### Simplified

I kept the data store as SQLite for simplicity. While Entity Framework Core would provide more features, the raw SQLite approach gives full control and keeps dependencies minimal. For a simple CRUD API at this stage, this is sufficient.

I used manual mappers instead of AutoMapper. While AutoMapper would reduce boilerplate, manual mappers are more explicit, easier to debug, and have no performance overhead.

I deferred adding authentication and authorization. While important for production, it was outside the scope of this refactoring exercise.

Updated project from .NET 8 to .NET 10 LTS for longer software support. The API remains operational and up-to-date.

### Deferred

Since the API now follows the async-await principles, passing cancellation tokens from the controller to database is now possible which can help prevent wasted resources and stop long-running operations when no longer needed. It is a simple step that only really affects the internal code structure of the project to pass around the tokens.

Integration Tests should be written atleast for the database repository, since its using a SQlLite database, using a simple in memory database would be enough for testing with proper test isolation.

### Alternatives Considered

I considered using Entity Framework Core instead of raw SQLite, but decided against it to keep the solution lightweight and maintain full control over queries. EF Core would add complexity and dependencies.

I considered using AutoMapper, but chose manual mappers for better control and simpler debugging. The mapping logic is straightforward enough that manual mapping is clear and maintainable.

I considered using a generic IMapper<TSource, TDestination> interface, but decided that for a single-entity API, a domain-specific ITodoMapper interface is more appropriate. It provides better type safety, explicit contracts, and follows the Interface Segregation Principle. If the project grows to multiple entities, a generic approach could be considered.

## How to Run

### Prerequisites

- .NET 10.0 SDK or later
- Windows, Linux, or macOS
- Visual Studio 2026 (I used VS2026 instead of cli commands for simplicity)

### Build

```bash
dotnet build
```

### Run

Navigate to the TodoApi directory and run:

```bash
cd TodoApi
dotnet run
```

The API will start and be available at the URL shown in the console output, e.g. `https://localhost:7186`.

Access Swagger UI at `http://localhost:7186/swagger` to explore and test the API endpoints(port may differ at runtime).

### Test

Run all tests:

```bash
dotnet test
```

## Testing Strategy

### Unit Tests

All unit tests follow the Given-When-Then structure for clarity and maintainability. Tests use xUnit assertions (not FluentAssertions) and Moq for mocking dependencies. The test structure makes it easy to understand what is being tested, under what conditions, and what the expected outcome is.

Test coverage includes:

- Service layer tests with mocked repositories
- Mapper tests for all mapping scenarios
- Controller tests with mocked services
- Validator tests for all validation rules

## API Documentation

API Documentation now lives in the swagger.json in `\TodoApi\swagger.json`

## Future Improvements

If I had more time, I would focus on the following enhancements:

### Authentication and Authorization

Add JWT-based authentication to secure the API. Implement role-based access control if different user roles are needed. This would include user registration, login endpoints, and token management.

### Caching

Implement caching for frequently accessed todos. Redis could be used for distributed caching in a multi-instance deployment. Cache invalidation strategies would need to be carefully designed.

### Pagination and Filtering

Add pagination to the Get All Todos endpoint to handle large datasets efficiently. Implement filtering by completion status, date ranges, and search functionality for titles and descriptions.

### Soft Delete

Instead of hard deletes, implement soft deletes with a DeletedAt timestamp. This allows for data recovery and audit trails while maintaining referential integrity.

### Database Migrations

Replace the simple database initialization with a proper migration system like EF Core migrations. This would make schema changes version-controlled and easier to manage across environments.

### API Versioning

Implement API versioning to allow for future breaking changes while maintaining backward compatibility. This could use URL-based or header-based versioning.

### Health Checks

Add health check endpoints to monitor database connectivity and overall API health. This is essential for production monitoring and load balancer integration.

### Rate Limiting

Implement rate limiting to prevent abuse and ensure fair usage. This could be done using middleware or a library like AspNetCoreRateLimit.

### Logging and Monitoring

Enhance logging with structured logging using Serilog. Add correlation IDs for request tracing. Integrate with application monitoring tools like Application Insights or Prometheus.

### Performance Optimization

Add database indexes on frequently queried columns. Implement connection pooling if using a connection pool manager. Consider read replicas for read-heavy workloads.

### Documentation

Generate comprehensive API documentation using Swagger/OpenAPI with detailed examples.

### Containerization

Create Dockerfile and docker-compose.yml for easy deployment. This would include the API, database, and any other required services.

### CI/CD Pipeline

Set up continuous integration and deployment pipelines. Include automated testing, code quality checks, and deployment to staging and production environments.