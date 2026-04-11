# Solution Documentation

**Candidate Name:** [Your Name]  
**Completion Date:** [Date]

---

## Problems Identified

_Describe the issues you found in the original implementation. Consider aspects like:_
- Architecture and design patterns
- Code quality and maintainability
- Security vulnerabilities
- Performance concerns
- Testing gaps

Hardcoded Dependencies: The controller was tightly coupled to the service using new TodoService(), making it impossible to unit test the controller in isolation.

Security Vulnerabilities: The original SQL queries used string interpolation, leaving the application wide open to SQL Injection attacks.

Improper Resource Management: The database connection string was hardcoded within the class, rather than managed via configuration, leading to path issues during test execution.

Non-RESTful API Design: Every endpoint used POST, which violates REST standards and makes the API less intuitive for clients and documentation tools like Swagger.

Lack of Interface Segregation: There was no interface for the service, preventing the use of Dependency Injection and Mocking in test suites.

---

## Architectural Decisions

_Explain the architecture you chose and why. Consider:_
- Design patterns applied
- Project structure changes
- Technology choices
- Separation of concerns

Dependency Injection (DI): Introduced an ITodoService interface and registered it as a Scoped service. This ensures the controller depends on abstractions, not implementations.

Repository-style Service Pattern: Centralized all database logic within TodoService with a private helper method (MapReaderToTodo) to follow the DRY (Don't Repeat Yourself) principle.

RESTful Routing: Refactored endpoints to use standard HTTP verbs (GET, POST, PUT, DELETE) and utilized route parameters (e.g., api/todo/{id}) for resource identification.

Configuration-Driven Pathing: Used IConfiguration to inject connection strings. This allows the app to switch between todos.db for production and todos_test.db for testing seamlessly.

---

## Trade-offs

_Discuss compromises you made and the reasoning behind them. Consider:_
- What did you prioritize?
- What did you defer or simplify?
- What alternatives did you consider?

Priority - Code Integrity: I prioritized SQL Parameterization and Dependency Injection over adding complex features like authentication, as security and testability are the foundations of a production-ready app.

Simplified Mapping: I manually mapped the SQLite reader to the Todo model. In a larger project, I would consider AutoMapper or Dapper, but for this test, manual mapping demonstrates a clear understanding of ADO.NET fundamentals.

---

## How to Run

### Prerequisites
.NET 8.0 SDK

Visual Studio 2022 or VS Code

### Build
dotnet build
```

### Run
dotnet run --project TodoApi

### Test
```bash
# Add your test commands
```

---

## API Documentation

### Endpoints

#### Create TODO
```
Method: [HTTP method]
URL: [endpoint]
Request Body: [example]
Response: [example]
```

#### Get TODO(s)
```
Method: [HTTP method]
URL: [endpoint]
Request: [example]
Response: [example]
```

#### Update TODO
```
Method: [HTTP method]
URL: [endpoint]
Request Body: [example]
Response: [example]
```

#### Delete TODO
```
Method: [HTTP method]
URL: [endpoint]
Request: [example]
Response: [example]
```

---

## Future Improvements

_What would you do if you had more time? Consider:_
- Additional features
- Performance optimizations
- Enhanced testing
- Better documentation
- Deployment considerations

[Your ideas here]
