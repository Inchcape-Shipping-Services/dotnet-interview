# Solution Documentation

**Candidate Name:** [CHITRARASU VENUGOPAL]  
**Completion Date:** [16/07/2026]

---

## Problems Identified

_Describe the issues you found in the original implementation. Consider aspects like:_
- Architecture and design patterns
- Code quality and maintainability
- Security vulnerabilities
- Performance concerns
- Testing gaps

The following issues were identified in the original implementation.

## Controller Issues

- Missing async/await implementation.
- Generic exception handling using try-catch in every action.
- Missing request validation.
- Returned inconsistent HTTP responses.
- Route naming was not RESTful.
- DTO classes were declared inside the controller.
- Used HTTP 200 for all responses.
- Missing proper status codes.

---

## Service Issues

### SQL Injection

SQL queries were created using string interpolation.
---

### Hardcoded Connection String

Original:

private string _connectionString = "Data Source=todos.db";

Issue:

- Difficult to change environments.
- Cannot support Development / QA / Production configurations.

Solution:

Move connection string into `appsettings.json`.

---

### Async Methods

Missed `async` and `await` for database calls.

---

### Database Access

Service directly handled SQLite operations.

Business logic and data access were tightly coupled.

---

## Model Issues

- No validation attributes.
- Nullable reference warnings.
- DTOs mixed with entities.

Solution:

Separated request DTOs from domain models.

---

## Program.cs Issues

- Database initialization inside Program.cs
- Hardcoded connection string
- No dependency injection for configuration

---

## Unit Testing Issues

Original tests

- Did not mock dependencies
- Used synchronous calls for async methods
- Failed because of dependency injection changes

---

## Architectural Decisions

_Explain the architecture you chose and why. Consider:_
- Design patterns applied
- Project structure changes
- Technology choices
- Separation of concerns

The project was refactored towards a layered architecture.

```
Controller
      │
      ▼
ITodoService
      │
      ▼
TodoService
      │
      ▼
SQLite Database
```

Reason:

- Separation of concerns
- Easier maintenance
- Better unit testing
- Easier dependency injection
- Scalable architecture

# Improvements Implemented

## Dependency Injection

Introduced constructor injection.

Instead of

new TodoService();

used

ITodoService

registered in

builder.Services.AddScoped<ITodoService, TodoService>();

---

## Parameterized SQL

Removed all SQL Injection vulnerabilities.

---

## Async Programming

Updated all CRUD methods to use

- OpenAsync()
- ExecuteReaderAsync()
- ExecuteScalarAsync()
- ExecuteNonQueryAsync()

---

## Better HTTP Responses

Examples

Success

```
200 OK
```

Invalid Request

```
400 Bad Request
```

Record Not Found

```
404 Not Found
```

Unexpected Error

```
500 Internal Server Error
```

---

## Validation

Added model validation.

Example

if (id == 0)
{
    return BadRequest();
}

---

## Better Error Messages

Example

```json
{
    "message": "Todo with Id 100 was not found."
}
```
---

## Trade-offs

_Discuss compromises you made and the reasoning behind them. Consider:_
- What did you prioritize?
- What did you defer or simplify?
- What alternatives did you consider?

During the refactoring, several design decisions were made to balance project requirements, simplicity, and development time.

### What I Prioritized

- `Code Quality and Maintainability`
  - Improved code readability by separating responsibilities between the Controller and Service layers.
  - Applied Dependency Injection to reduce coupling and improve testability.
  - Converted database operations to asynchronous methods using `async`/`await`.

- `Security`
  - Replaced string-interpolated SQL queries with parameterized queries to prevent SQL Injection attacks.
  - Added input validation for request parameters and returned appropriate HTTP status codes.

- `REST API Best Practices`
  - Returned meaningful HTTP responses (`200 OK`, `400 Bad Request`, `404 Not Found`, `500 Internal Server Error`).
  - Included descriptive error messages for failed operations.
  - Standardized API responses to improve client usability.

- `Testing`
  - Added xUnit test cases for controller actions.
  - Used Moq to isolate the controller from the service layer during unit testing.
  - Verified both HTTP response types and response bodies.

---

### What I Deferred or Simplified

Due to the scope of the assignment, some improvements were intentionally left for future iterations.

- The project continues to use `raw SQLite commands` instead of Entity Framework Core.
- A dedicated `Repository layer` was not introduced, so the service still communicates directly with the database.
- Global Exception Handling Middleware was not implemented; exception handling remains inside controller actions.
- Logging (`ILogger` or Serilog) was not added.
- Authentication and Authorization (JWT) were not implemented.
- Request validation was kept simple instead of using FluentValidation.
- API response objects were not fully standardized into a common response model.

---

### Alternatives Considered

Several alternative approaches were considered during the refactoring.

#### Repository Pattern

Instead of allowing the service to communicate directly with SQLite, introducing an `ITodoRepository` would better separate business logic from data access.

```
Controller
      │
      ▼
Service
      │
      ▼
Repository
      │
      ▼
SQLite
```

This approach would make the service easier to unit test and better align with Clean Architecture.

---

#### Entity Framework Core

Entity Framework Core was considered as an alternative to raw SQL because it provides:

- LINQ queries
- Change tracking
- Database migrations
- Improved maintainability

However, raw SQLite commands were retained to keep the project lightweight and to demonstrate direct SQL operations.

---

#### Global Exception Middleware

Instead of wrapping every controller action in a `try-catch` block, a centralized Exception Handling Middleware could be implemented.

Benefits include:

- Less repetitive code
- Consistent error responses
- Easier maintenance

This was deferred to keep the implementation focused on the assignment requirements.

---

#### API Response Wrapper

A common response model such as:

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}

would provide consistent API responses across all endpoints.

For simplicity, the current implementation returns standard ASP.NET Core response types with anonymous objects where appropriate.

---

### Overall Decision

The primary focus was to improve the existing codebase by addressing security vulnerabilities, adopting dependency injection, following RESTful API practices, improving asynchronous programming, and increasing testability without introducing unnecessary complexity.

The resulting solution provides a cleaner, more maintainable foundation while leaving room for future enhancements such as a Repository layer, Entity Framework Core, global exception handling, authentication, and advanced validation.

---

## How to Run

### Prerequisites
Verify the .NET SDK installation:

```bash
dotnet --version
```

### Build
Clone the repository and restore the required NuGet packages.

```bash
git clone <repository-url>
cd TodoApi

dotnet restore

dotnet build
```

### Run
Start the ASP.NET Core Web API.

```bash
dotnet run
```
The application will automatically:

- Create the SQLite database (`todos.db`) if it does not exist.
- Create the `Todos` table during application startup.
- Start the Web API.

Swagger UI is available at:
http://localhost:5164/swagger

### Test
Run all unit tests.

```bash
dotnet test
```

---

## API Documentation

### Endpoints

#### Create TODO
```
Method: POST
URL: http://localhost:5164/api/CreateTodo
Request Body: 
```
{
  "id": 5,
  "title": "Create ToDo",
  "description": "Creating new ToDo list",
  "isCompleted": true,
  "createdAt": "2026-07-16T02:58:15.135Z"
}
```
Response: 
{
  "message": "Todo Added Successfully"
}
```

#### Get TODO(s)
```
Method: GET
URL: http://localhost:5164/api/GetTodo/5
Request: 5
Response: 
{
  "id": 5,
  "title": "Create ToDo",
  "description": "Creating new ToDo list",
  "isCompleted": true,
  "createdAt": "2026-07-16T08:36:12.7466682+05:30"
}
```

#### Update TODO
```
Method: PUT
URL: http://localhost:5164/api/UpdateTodo
Request Body: 
{
  "id": 5,
  "title": "Updated ToDo",
  "description": "Updating Existing ToDo",
  "isCompleted": true
}
Response: 
{
  "message": "Todo Updated Successfully"
}
```

#### Delete TODO
```
Method: DELETE
URL: http://localhost:5164/api/DeleteTodo/5
Request: 5
Response: 
{
  "message": "Todo deleted successfully"
}
```

---

## Future Improvements

_What would you do if you had more time? Consider:_
- Additional features
- Performance optimizations
- Enhanced testing
- Better documentation
- Deployment considerations

If more development time were available, the following improvements would be implemented.

## Repository Pattern

Introduce

```
ITodoRepository
```

to completely separate data access from business logic.

---

## Entity Framework Core

Replace raw SQLite commands with

- DbContext
- LINQ
- EF Core Migrations

---

## Global Exception Handling

Replace try-catch blocks with

```
Exception Middleware
```

or

```
IExceptionHandler
```

available in ASP.NET Core 8.

---

## Logging

Integrate

```
ILogger<T>
```

or

```
Serilog
```

for structured logging.

---

## Fluent Validation

Replace manual validation with

```
FluentValidation
```

---

## AutoMapper

Map DTOs to entities using

```
AutoMapper
```

---

## Authentication

Implement

- JWT Authentication
- Role-based Authorization

---

## Configuration

Move

- Connection Strings
- Logging
- Application Settings

to

```
appsettings.json
```

---

## API Versioning

Support

```
/api/v1
/api/v2
```

---

## CI/CD

Create a GitHub Actions pipeline to

- Restore
- Build
- Test
- Publish

automatically.
