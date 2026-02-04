# Solution Documentation

**Candidate Name:** Nitish Raj  
**Completion Date:** February 4, 2026

---

## Problems Identified

### Security Vulnerabilities
1. **Critical: SQL Injection** - All database queries used string interpolation instead of parameterized queries, making the application vulnerable to SQL injection attacks
   - Found in: `CreateTodo`, `GetTodoById`, `UpdateTodo`, `DeleteTodo` methods
   - Example: `command.CommandText = $"SELECT * FROM Todos WHERE Id = {id}"`

### Architecture Issues
2. **No Dependency Injection** - TodoService was instantiated directly in controller methods using `new TodoService()`, violating dependency inversion principle
3. **Wrong HTTP Methods** - All endpoints used POST instead of proper REST verbs (GET, PUT, DELETE)
4. **Poor Route Design** - Routes like `/api/createTodo` instead of RESTful `/api/todos`
5. **No Interface Abstraction** - TodoService had no interface, making it difficult to test and swap implementations
6. **DTOs in Controller File** - Request models were defined inside the controller file instead of separate files

### Code Quality Issues
7. **No Input Validation** - No validation for required fields like Title
8. **Hardcoded Connection String** - Database connection string hardcoded in service class
9. **Inconsistent Error Handling** - Generic exception catching without proper logging

### Testing Issues
10. **Poor Test Quality** - Tests had meaningless names like `Test1`, `TestEverything`
11. **No Negative Test Cases** - Only happy path scenarios were tested
12. **Shared Database State** - Tests depended on shared database, causing potential conflicts
13. **No Isolation** - Tests could affect each other's results

---

## Architectural Decisions

### 1. Dependency Injection Pattern
- **Decision**: Introduced `ITodoService` interface and registered it with ASP.NET Core DI container
- **Why**: Enables loose coupling, easier testing, and follows SOLID principles
- **Implementation**: Added interface, registered as scoped service in `Program.cs`

### 2. RESTful API Design
- **Decision**: Changed all endpoints to use proper HTTP verbs and RESTful routes
- **Why**: Follows REST conventions, makes API intuitive and standard-compliant
- **Changes**:
  - `POST /api/createTodo` → `POST /api/todos`
  - `POST /api/getTodo` → `GET /api/todos` and `GET /api/todos/{id}`
  - `POST /api/updateTodo` → `PUT /api/todos/{id}`
  - `POST /api/deleteTodo` → `DELETE /api/todos/{id}`

### 3. Parameterized Queries
- **Decision**: Replaced all string interpolation with parameterized SQL queries
- **Why**: Prevents SQL injection attacks, improves security
- **Implementation**: Used `command.Parameters.AddWithValue()` for all queries

### 4. Input Validation
- **Decision**: Added validation for required fields at controller level
- **Why**: Ensures data integrity, provides clear error messages to clients
- **Implementation**: Check for null/empty Title before processing requests

### 5. Proper HTTP Status Codes
- **Decision**: Return appropriate status codes (201 Created, 204 No Content, 404 Not Found)
- **Why**: Follows HTTP standards, makes API responses clear and predictable

### 6. Organized Project Structure
- **Decision**: Moved DTOs to Models folder, created separate files for each model
- **Why**: Improves maintainability and follows separation of concerns

---

## Trade-offs

### What I Prioritized
1. **Security First** - Fixed SQL injection vulnerabilities as highest priority
2. **Minimal Changes** - Made only necessary changes to meet production standards
3. **Testing Quality** - Rewrote tests to be meaningful with both positive and negative cases

### What I Kept Simple
1. **Database Layer** - Kept SQLite with direct ADO.NET instead of introducing Entity Framework
   - **Reason**: Requirement was minimal changes; EF would be a major refactor
2. **Configuration** - Left connection string in service class
   - **Reason**: Moving to appsettings.json would require additional configuration setup
3. **Validation** - Basic validation only for Title field
   - **Reason**: Focused on critical issues; comprehensive validation can be added later

### Alternatives Considered
1. **Repository Pattern** - Considered but decided against to keep changes minimal
2. **Entity Framework** - Would improve code but represents major architectural change
3. **FluentValidation** - Better validation approach but adds complexity for this scope

---

## How to Run

### Prerequisites
- .NET 8.0 SDK or later
- Windows/Linux/macOS

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run --project TodoApi
```

The API will start on `https://localhost:7XXX` (port varies). Swagger UI will be available at `https://localhost:7XXX/swagger`

### Test
```bash
dotnet test
```

All tests should pass. The test suite includes 21 test cases covering both positive and negative scenarios.

---

## API Documentation

### Base URL
```
https://localhost:7XXX/api/todos
```

### Endpoints

#### Create TODO
```http
POST /api/todos
Content-Type: application/json

Request Body:
{
  "title": "Buy groceries",
  "description": "Milk, eggs, bread",
  "isCompleted": false
}

Response: 201 Created
Location: /api/todos/1
{
  "id": 1,
  "title": "Buy groceries",
  "description": "Milk, eggs, bread",
  "isCompleted": false,
  "createdAt": "2026-02-04T16:28:00Z"
}
```

#### Get All TODOs
```http
GET /api/todos

Response: 200 OK
[
  {
    "id": 1,
    "title": "Buy groceries",
    "description": "Milk, eggs, bread",
    "isCompleted": false,
    "createdAt": "2026-02-04T16:28:00Z"
  },
  {
    "id": 2,
    "title": "Finish assignment",
    "description": "Complete refactoring",
    "isCompleted": true,
    "createdAt": "2026-02-04T16:30:00Z"
  }
]
```

#### Get TODO by ID
```http
GET /api/todos/1

Response: 200 OK
{
  "id": 1,
  "title": "Buy groceries",
  "description": "Milk, eggs, bread",
  "isCompleted": false,
  "createdAt": "2026-02-04T16:28:00Z"
}

Response: 404 Not Found (if ID doesn't exist)
```

#### Update TODO
```http
PUT /api/todos/1
Content-Type: application/json

Request Body:
{
  "title": "Buy groceries - Updated",
  "description": "Milk, eggs, bread, cheese",
  "isCompleted": true
}

Response: 200 OK
{
  "id": 1,
  "title": "Buy groceries - Updated",
  "description": "Milk, eggs, bread, cheese",
  "isCompleted": true
}

Response: 404 Not Found (if ID doesn't exist)
Response: 400 Bad Request (if title is empty)
```

#### Delete TODO
```http
DELETE /api/todos/1

Response: 204 No Content (success)
Response: 404 Not Found (if ID doesn't exist)
```

---

## Future Improvements

### If I Had More Time

#### 1. Database Layer Improvements
- Implement Repository Pattern for better separation of concerns
- Add Entity Framework Core for better ORM support
- Move connection string to `appsettings.json`
- Add database migrations support
- Implement connection pooling optimization

#### 2. Enhanced Validation
- Add FluentValidation library for comprehensive validation rules
- Validate Title length (min/max)
- Add custom validation attributes
- Implement business rule validation

#### 3. Better Error Handling
- Implement global exception handling middleware
- Add structured logging (Serilog)
- Create custom exception types
- Return consistent error response format

#### 4. Testing Improvements
- Add integration tests with WebApplicationFactory
- Implement test database isolation (separate DB per test)
- Add performance/load testing
- Increase code coverage to 90%+

#### 5. API Enhancements
- Add pagination for GetAllTodos
- Implement filtering and sorting
- Add search functionality
- Support partial updates (PATCH)
- Add API versioning

#### 6. Security Enhancements
- Add authentication and authorization (JWT)
- Implement rate limiting
- Add CORS configuration
- Input sanitization middleware
- Add request/response encryption

#### 7. Production Readiness
- Add health check endpoints
- Implement caching (Redis)
- Add API documentation (OpenAPI/Swagger annotations)
- Docker containerization
- CI/CD pipeline setup
- Monitoring and metrics (Application Insights)

#### 8. Code Quality
- Add XML documentation comments
- Implement code analysis rules
- Add pre-commit hooks
- Setup SonarQube for code quality metrics
